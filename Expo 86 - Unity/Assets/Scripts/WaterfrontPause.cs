using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(ExpoFirstPersonController), typeof(WaterfrontReturn))]
public sealed class WaterfrontPause : MonoBehaviour
{
    [SerializeField] VisualTreeAsset layout;
    [SerializeField] Transform destinations;

    ExpoFirstPersonController player;
    WaterfrontReturn recovery;
    PanelSettings panel;
    VisualElement shade, main, list, controls, options, stops, speedBoost;
    VisualElement card;
    readonly System.Collections.Generic.List<Destination> targets = new();
    Destination hoveredPin, focusedPin, pressed;

    sealed class Destination
    {
        public Transform marker;
        public Button row;
        public VisualElement pin, area;

        public float Coverage(Vector2 point)
        {
            if (area == null || !area.worldBound.Contains(point)) return 0;
            var mask = area.resolvedStyle.backgroundImage.texture;
            if (!mask || !mask.isReadable) return 0;

            // The authored overlay stretches its cropped mask across the entire rect.
            // Texture pixels start at bottom left, UI Toolkit starts at top left.
            var rect = area.worldBound;
            int x = (int)((point.x - rect.x) / rect.width * mask.width);
            int y = (int)((point.y - rect.y) / rect.height * mask.height);
            return mask.GetPixel(x, mask.height - 1 - y).a;
        }
    }
    Label interactionPrompt, rideSpeedHint;
    Camera pavilionView;
    VisualElement pavilionCard;
    Label pavilionName, pavilionDescription;
    PavilionIdentity viewedPavilion;
    float pavilionLookStarted;
    const float PavilionLookDelay = 0.25f;
    const float RideSpeedHintDelay = 3f;
    const string ShadowModePreference = "Expo86.ShadowMode";
    const string LegacyShadowsPreference = "Expo86.RealtimeShadows";
    float rideStarted = -1f;
    const float PavilionRayDistance = 160f;
    float previousScale;
    float scaleBeforeBoost;
    bool boosting;
    bool open, choosing;

    void Start()
    {
        if (!layout) return;
        player = GetComponent<ExpoFirstPersonController>();
        recovery = GetComponent<WaterfrontReturn>();
        panel = ScriptableObject.CreateInstance<PanelSettings>();
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1280, 720);
        panel.match = 1;
        var document = gameObject.AddComponent<UIDocument>();
        document.panelSettings = panel;
        document.visualTreeAsset = layout;
        var root = document.rootVisualElement;
        // Keep the overlay full-screen even when only absolute children are visible.
        root.StretchToParentSize();
        root.pickingMode = PickingMode.Ignore;
        root.style.unityFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        shade = root.Q("shade");
        shade.style.display = DisplayStyle.None;
        speedBoost = root.Q("speed-boost");
        rideSpeedHint = root.Q<Label>("ride-speed-hint");
        if (speedBoost != null) speedBoost.style.display = DisplayStyle.None;
        interactionPrompt = root.Q<Label>("interaction-prompt");
        pavilionView = GetComponentInChildren<Camera>();
        pavilionCard = root.Q("pavilion-card");
        pavilionName = root.Q<Label>("pavilion-name");
        pavilionDescription = root.Q<Label>("pavilion-description");
        card = root.Q("card");
        main = root.Q("main");
        list = root.Q("list");
        controls = list.Q("controls");
        stops = list.Q("stops");
        options = list.Q("options");
        BindOptions();
        main.Q<Button>("resume").clicked += Resume;
        main.Q<Button>("show-controls").clicked += () => ShowPage(controls);
        list.Q<Button>("back").clicked += () => ShowPage(main);
        var teleport = main.Q<Button>("teleport");
        teleport.style.display = DisplayStyle.None;
        if (destinations && destinations.childCount > 0)
        {
            teleport.style.display = DisplayStyle.Flex;
            teleport.clicked += () => ShowPage(stops);
            var map = stops.Q("site-map");
            var rows = stops.Q("destinations");
            foreach (Transform marker in destinations)
            {
                var row = new Button(() => Travel(marker)) { text = marker.name };
                // The first word in each marker name is its zone colour.
                var zone = "zone-" + marker.name.Split(' ')[0].ToLowerInvariant();
                row.AddToClassList(zone);
                rows.Add(row);
                if (map != null) BindPin(map, row, marker, zone);
            }
            if (map != null) BindMap(map);
        }
    }

    void BindOptions()
    {
        BindShadows(options.Q<Button>("shadows-toggle"));
        var sensitivity = options.Q<SliderInt>("sensitivity");
        var percent = options.Q<Label>("sensitivity-value");
        sensitivity.SetValueWithoutNotify(player.MouseSensitivityPercent / 5);
        percent.text = $"{player.MouseSensitivityPercent}%";
        sensitivity.RegisterValueChangedCallback(evt =>
        {
            player.SetMouseSensitivity(evt.newValue * 5);
            percent.text = $"{player.MouseSensitivityPercent}%";
        });
        var toggle = options.Q<Button>("transport-limits-title");
        bool expanded = false;
        var down = options.Q<Button>("transport-speed-down");
        var up = options.Q<Button>("transport-speed-up");
        var value = options.Q<Label>("transport-speed-value");
        var limits = options.Q("transport-limits");
        var monorail = limits.Q<Label>("monorail-speed-limit");
        var skytrain = limits.Q<Label>("skytrain-speed-limit");
        var hsst = limits.Q<Label>("hsst-speed-limit");
        var skyride = limits.Q<Label>("skyride-speed-limit");
        var ferry = limits.Q<Label>("ferry-speed-limit");

        void Refresh()
        {
            int multiplier = TransportationSettings.SpeedMultiplier;
            value.text = multiplier == TransportationSettings.DefaultSpeedMultiplier
                ? $"{multiplier}x (Default)"
                : $"{multiplier}x";
            down.SetEnabled(multiplier > 1);
            up.SetEnabled(TransportationSettings.CanIncreaseSpeed);

            bool hasLimits = SetSpeedLimit<MonorailCar>(monorail, multiplier, car => car.topSpeed);
            hasLimits |= SetSpeedLimit<SkyTrainService>(skytrain, multiplier,
                train => train.stadiumShuttle ? 0f : train.cruise);
            hasLimits |= SetSpeedLimit<HSSTShuttle>(hsst, multiplier, _ => HSSTShuttle.TopSpeed);
            hasLimits |= SetSpeedLimit<SkyrideLine>(skyride, multiplier, line => line.lineSpeed);
            hasLimits |= SetSpeedLimit<ExpoFerryFleet>(ferry, multiplier, fleet => fleet.CruiseSpeed);
            toggle.style.display = hasLimits ? DisplayStyle.Flex : DisplayStyle.None;
            toggle.EnableInClassList("expanded", expanded);
            limits.style.display = hasLimits && expanded ? DisplayStyle.Flex : DisplayStyle.None;
        }

        down.clicked += () => { TransportationSettings.ChangeSpeed(false); Refresh(); };
        up.clicked += () => { TransportationSettings.ChangeSpeed(true); Refresh(); };
        toggle.clicked += () => { expanded = !expanded; Refresh(); };
        main.Q<Button>("show-options").clicked += () => { expanded = false; Refresh(); ShowPage(options); };
    }

    void BindShadows(Button button)
    {
        if (button == null) return;
        var shadows = FindAnyObjectByType<ExpoBakedSunShadows>();
        if (!pavilionView || pavilionView != Camera.main || !shadows || !shadows.SupportsShadowToggle)
        {
            button.parent.style.display = DisplayStyle.None;
            return;
        }

        var cameraData = pavilionView.GetUniversalAdditionalCameraData();
        // Preserve the saved Full (0) and Static Only (1) choices as On and Off.
        const int On = 0, Off = 1;
        bool wasOff = PlayerPrefs.GetInt(LegacyShadowsPreference, 1) == 0;
        bool disabled = PlayerPrefs.GetInt(ShadowModePreference, wasOff ? Off : On) == Off;

        void ApplyMode()
        {
            cameraData.renderShadows = !disabled;
            button.text = disabled ? "Off" : "On";
        }

        ApplyMode();
        button.clicked += () =>
        {
            disabled = !disabled;
            ApplyMode();
            PlayerPrefs.SetInt(ShadowModePreference, disabled ? Off : On);
            PlayerPrefs.Save();
        };
    }

    static bool SetSpeedLimit<T>(Label value, int multiplier, Func<T, float> getSpeed) where T : MonoBehaviour
    {
        float speed = 0f;
        foreach (var service in FindObjectsByType<T>())
        {
            if (service.isActiveAndEnabled)
                speed = Mathf.Max(speed, getSpeed(service));
        }

        bool available = speed > 0f;
        value.parent.style.display = available ? DisplayStyle.Flex : DisplayStyle.None;
        if (available) value.text = $"{speed * multiplier * 3.6f:0.#} km/h";
        return available;
    }

    void Travel(Transform marker)
    {
        if (!open || !marker) return;
        recovery.Teleport(marker);
        Resume();
    }

    Destination Pick(Vector2 point)
    {
        // Pins remain selectable even where they extend past the shoreline.
        foreach (var target in targets)
        {
            var bounds = target.pin.worldBound;
            if ((point - bounds.center).sqrMagnitude <= bounds.width * bounds.width * .25f)
                return target;
        }
        // Antialiased borders may cover two masks. Use the stronger tint.
        Destination best = null;
        float strongest = 0.08f;
        foreach (var target in targets)
        {
            float coverage = target.Coverage(point);
            if (coverage <= strongest) continue;
            strongest = coverage;
            best = target;
        }
        return best;
    }

    void BindMap(VisualElement map)
    {
        map.RegisterCallback<PointerEnterEvent>(e => SetHighlight(Pick(e.position), focusedPin));
        map.RegisterCallback<PointerMoveEvent>(e => SetHighlight(Pick(e.position), focusedPin));
        map.RegisterCallback<PointerLeaveEvent>(_ =>
        {
            pressed = null;
            SetHighlight(null, focusedPin);
        });
        map.RegisterCallback<PointerDownEvent>(e =>
        {
            pressed = e.button == 0 ? Pick(e.position) : null;
        });
        map.RegisterCallback<PointerCancelEvent>(_ => pressed = null);
        map.RegisterCallback<ClickEvent>(e =>
        {
            var target = pressed;
            pressed = null;
            if (e.button == 0 && target != null && target == Pick(e.position))
                Travel(target.marker);
        });
    }

    void BindPin(VisualElement map, Button row, Transform marker, string zone)
    {
        var position = marker.position;
        // Orthographic X/Z extent baked by Research/build_waterfront_map.py.
        var pin = new VisualElement { pickingMode = PickingMode.Ignore };
        pin.AddToClassList("map-pin");
        pin.AddToClassList(zone);
        pin.style.left = Length.Percent((position.x + 1920f) / 2080f * 100f);
        pin.style.top = Length.Percent((590f - position.z) / 936f * 100f);
        var target = new Destination
        {
            marker = marker, row = row, pin = pin, area = map.Q(className: zone)
        };
        targets.Add(target);
        map.Add(pin);
        row.RegisterCallback<PointerEnterEvent>(_ => SetHighlight(target, focusedPin));
        row.RegisterCallback<PointerLeaveEvent>(_ =>
        {
            if (hoveredPin == target) SetHighlight(null, focusedPin);
        });
        row.RegisterCallback<FocusEvent>(_ => SetHighlight(hoveredPin, target));
        row.RegisterCallback<BlurEvent>(_ =>
        {
            if (focusedPin == target) SetHighlight(hoveredPin, null);
        });
    }

    void SetHighlight(Destination hovered, Destination focused)
    {
        var previous = hoveredPin ?? focusedPin;
        hoveredPin = hovered;
        focusedPin = focused;
        var current = hovered ?? focused;
        if (current == previous) return;
        MarkZone(previous, false);
        MarkZone(current, true);
    }

    static void MarkZone(Destination target, bool active)
    {
        if (target == null) return;
        target.pin.EnableInClassList("highlight", active);
        target.row.EnableInClassList("highlight", active);
        target.area?.EnableInClassList("highlight", active);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        SetBoost(!open && Application.isFocused && keyboard?.zKey.isPressed == true);
        if (shade == null || keyboard == null) return;
        if (!keyboard.escapeKey.wasPressedThisFrame && !keyboard.backquoteKey.wasPressedThisFrame) return;
        if (choosing) ShowPage(main);
        else if (open) Resume();
        else
        {
            open = player.MenuOpen = true;
            SetBoost(false);
            previousScale = Time.timeScale;
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ShowPage(main);
            shade.style.display = DisplayStyle.Flex;
        }
    }

    void LateUpdate()
    {
        UpdatePavilionCard();
        bool riding = player && (player.Riding || player.GroundedMovingFloor);
        float now = Time.unscaledTime;
        if (!riding) rideStarted = -1f;
        else if (rideStarted < 0f) rideStarted = now;

        bool showRideHint = riding && !open && !boosting && now - rideStarted >= RideSpeedHintDelay;
        if (rideSpeedHint != null)
            rideSpeedHint.style.display = showRideHint ? DisplayStyle.Flex : DisplayStyle.None;
        pavilionCard?.EnableInClassList("with-speed-control", boosting || (rideSpeedHint != null && showRideHint));
        if (interactionPrompt == null) return;

        string prompt = player.InteractionPrompt;
        bool visible = !string.IsNullOrEmpty(prompt);
        interactionPrompt.EnableInClassList("available", visible);
        if (visible && interactionPrompt.text != prompt) interactionPrompt.text = prompt;
    }

    readonly VehicleSightline sightline = new();

    void UpdatePavilionCard()
    {
        if (pavilionCard == null || pavilionName == null || pavilionDescription == null) return;

        PavilionIdentity target = null;
        if (!open && Application.isFocused && pavilionView)
        {
            var ray = new Ray(pavilionView.transform.position, pavilionView.transform.forward);
            float distance = PavilionRayDistance;
            if (sightline.Cast(ray, player ? player.OccupiedVehicle : null, ref distance, out var hit))
            {
                distance = hit.distance;
                var identity = hit.collider.GetComponentInParent<PavilionIdentity>();
                if (identity && identity.AcceptsCollider(hit.collider))
                {
                    var primary = identity.ResolveSurface(hit);
                    if (hit.distance <= primary.ViewingDistance) target = primary;
                }
            }

            target = PavilionIdentity.FindVisualTarget(ray, distance) ?? target;
            if (target && string.IsNullOrWhiteSpace(target.DisplayName)) target = null;
        }

        if (target != viewedPavilion)
        {
            if (!target || !viewedPavilion || target.DisplayName != viewedPavilion.DisplayName)
                pavilionLookStarted = Time.unscaledTime;
            viewedPavilion = target;
        }

        bool visible = target && Time.unscaledTime - pavilionLookStarted >= PavilionLookDelay;
        pavilionCard.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (!visible) return;

        if (pavilionName.text != target.DisplayName) pavilionName.text = target.DisplayName;
        if (pavilionDescription.text != target.Description) pavilionDescription.text = target.Description;
        pavilionDescription.style.display = string.IsNullOrWhiteSpace(target.Description)
            ? DisplayStyle.None : DisplayStyle.Flex;
    }

    void ShowPage(VisualElement page)
    {
        pressed = null;
        SetHighlight(null, null);
        card.EnableInClassList("map-open", page == stops);
        card.EnableInClassList("options-open", page == options);
        choosing = page != main;
        main.style.display = choosing ? DisplayStyle.None : DisplayStyle.Flex;
        list.style.display = choosing ? DisplayStyle.Flex : DisplayStyle.None;
        controls.style.display = page == controls ? DisplayStyle.Flex : DisplayStyle.None;
        stops.style.display = page == stops ? DisplayStyle.Flex : DisplayStyle.None;
        options.style.display = page == options ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void Resume()
    {
        if (!open) return;
        shade.style.display = DisplayStyle.None;
        open = choosing = player.MenuOpen = false;
        player.ResumeFrame = Time.frameCount;
        Time.timeScale = previousScale;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void SetBoost(bool held)
    {
        if (held == boosting) return;
        if (held) scaleBeforeBoost = Time.timeScale;
        Time.timeScale = held ? scaleBeforeBoost * 5f : scaleBeforeBoost;
        boosting = held;
        if (speedBoost != null)
            speedBoost.style.display = boosting ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused) SetBoost(false);
    }

    void OnDisable()
    {
        SetBoost(false);
        Resume();
    }

    void OnDestroy()
    {
        if (panel) Destroy(panel);
    }
}
