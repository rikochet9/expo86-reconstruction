using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshRenderer))]
public sealed class PlazaFlagWind : MonoBehaviour
{
    private static readonly int WindEnabled = Shader.PropertyToID("_FlagWind");

    private MeshRenderer flagRenderer;
    private MaterialPropertyBlock properties;

    private void OnEnable()
    {
        if (!Application.isPlaying)
            return;

        flagRenderer = GetComponent<MeshRenderer>();
        properties ??= new MaterialPropertyBlock();
        SetWindEnabled(1f);
    }

    private void OnDisable()
    {
        if (flagRenderer != null)
            SetWindEnabled(0f);
    }

    private void SetWindEnabled(float value)
    {
        flagRenderer.GetPropertyBlock(properties);
        properties.SetFloat(WindEnabled, value);
        flagRenderer.SetPropertyBlock(properties);
    }
}
