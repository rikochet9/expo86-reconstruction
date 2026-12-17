using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class ExpoStaticSunShadowAuthor
{
    const string ShaderName = "Hidden/Expo/OfflineStaticShadowBake";
    const int Width = 4096;
    const int Height = 2048;
    static readonly Bounds Coverage = new Bounds(new Vector3(-725f, 60f, 0f), new Vector3(2750f, 140f, 1900f));
    const string Menu = "Tools/Expo 86/Bake Static Sun Shadows";
    const string ScenePath = "Assets/Scenes/Expo86.unity";
    const string AtlasPath = "Assets/Data/Fairgrounds/Expo Static Sun Depth.png";
    const ImportAssetOptions ImportOptions = ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate;

    [MenuItem(Menu)]
    public static void BakeForScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null)
            throw new InvalidOperationException("Open the Expo86 scene in Edit mode before baking its static sun shadows.");

        var scene = SceneManager.GetActiveScene();
        if (scene.path == ScenePath)
        {
            BakeAndSave(scene);
            return;
        }
        if (!Application.isBatchMode)
            throw new InvalidOperationException("Open the Expo86 scene before baking its static sun shadows.");
        for (var i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty)
                throw new InvalidOperationException("Save open scenes before baking the Expo86 scene.");

        var previousSetup = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            BakeAndSave(EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single));
        }
        catch
        {
            if (previousSetup.Length > 0 && previousSetup.All(item => !string.IsNullOrEmpty(item.path)))
                EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
            throw;
        }
    }

    static void BakeAndSave(Scene scene)
    {
        if (scene.path != ScenePath || !scene.isLoaded || scene.isDirty)
            throw new InvalidOperationException("Save the Expo86 scene before baking its static sun shadows.");

        var roots = scene.GetRootGameObjects();
        var sun = roots.SelectMany(root => root.GetComponentsInChildren<Light>())
            .SingleOrDefault(light => light.enabled && light.type == LightType.Directional && light.name == "Sun");
        if (!sun)
            throw new InvalidOperationException("The Expo86 scene requires an active directional light named Sun.");
        var existing = roots.SelectMany(root => root.GetComponentsInChildren<ExpoBakedSunShadows>(true)).SingleOrDefault();
        var candidates = roots.SelectMany(root => root.GetComponentsInChildren<MeshRenderer>())
            .Where(IsBakeEligible).Cast<Renderer>().ToArray();

        byte[] png;
        var bakedTexture = Bake(candidates, sun.transform.forward, out var u, out var v, out var depth, out var bakedCasters);
        try
        {
            png = bakedTexture.EncodeToPNG();
            if (png == null || png.Length == 0)
                throw new InvalidOperationException("Could not encode the static sun shadow depth atlas.");
        }
        finally
        {
            Object.DestroyImmediate(bakedTexture);
        }

        var atlasFile = Path.Combine(Application.dataPath, AtlasPath.Substring("Assets/".Length));
        var metaFile = atlasFile + ".meta";
        var previousAtlas = File.Exists(atlasFile) ? File.ReadAllBytes(atlasFile) : null;
        var previousMeta = File.Exists(metaFile) ? File.ReadAllBytes(metaFile) : null;
        var previousGuid = AssetDatabase.AssetPathToGUID(AtlasPath, AssetPathToGUIDOptions.OnlyExistingAssets);
        var previousConfiguration = existing ? EditorJsonUtility.ToJson(existing) : null;
        ExpoBakedSunShadows added = null;
        bool configurationChanged = false;
        WriteAtomically(atlasFile, png);
        try
        {
            var atlas = ImportAtlas();
            if (!string.IsNullOrEmpty(previousGuid) && AssetDatabase.AssetPathToGUID(AtlasPath) != previousGuid)
                throw new InvalidOperationException("The existing depth atlas changed its asset GUID.");

            // A scene-only Undo after a rebake would pair old projection data with the new PNG.
            var shadows = existing ? existing : (added = sun.gameObject.AddComponent<ExpoBakedSunShadows>());
            configurationChanged = true;
            shadows.Configure(bakedCasters, atlas, sun, u, v, depth);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new IOException("Could not save the Expo86 static sun shadow configuration.");
        }
        catch
        {
            try
            {
                RestoreFile(atlasFile, previousAtlas);
                RestoreFile(metaFile, previousMeta);
                if (previousAtlas != null)
                    AssetDatabase.ImportAsset(AtlasPath, ImportOptions);
                else
                    AssetDatabase.Refresh(ImportOptions);
            }
            finally
            {
                if (added)
                    Object.DestroyImmediate(added);
                else if (configurationChanged)
                    EditorJsonUtility.FromJsonOverwrite(previousConfiguration, existing);
            }
            throw;
        }
        Debug.Log($"Baked {bakedCasters.Length} of {candidates.Length} static caster candidates into {AtlasPath} ({png.Length:N0} bytes).");
    }

    static Texture2D ImportAtlas()
    {
        AssetDatabase.ImportAsset(AtlasPath, ImportOptions);
        var importer = AssetImporter.GetAtPath(AtlasPath) as TextureImporter;
        if (!importer)
            throw new InvalidOperationException("Could not import the static sun shadow depth atlas.");

        importer.textureType = TextureImporterType.Default;
        importer.sRGBTexture = false;
        importer.ignorePngGamma = true;
        importer.alphaSource = TextureImporterAlphaSource.None;
        importer.alphaIsTransparency = false;
        importer.mipmapEnabled = false;
        importer.isReadable = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.maxTextureSize = Width;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.filterMode = FilterMode.Point;
        importer.wrapMode = TextureWrapMode.Clamp;

        var web = importer.GetPlatformTextureSettings("WebGL");
        web.overridden = true;
        web.maxTextureSize = Width;
        web.format = TextureImporterFormat.RG16;
        web.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SetPlatformTextureSettings(web);
        importer.SaveAndReimport();

        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
        var appliedWeb = importer.GetPlatformTextureSettings("WebGL");
        if (!atlas || atlas.width != Width || atlas.height != Height || atlas.mipmapCount != 1 ||
            atlas.filterMode != FilterMode.Point || atlas.wrapMode != TextureWrapMode.Clamp || importer.sRGBTexture ||
            !appliedWeb.overridden || appliedWeb.format != TextureImporterFormat.RG16 ||
            (EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL && atlas.format != TextureFormat.RG16))
            throw new InvalidOperationException($"The depth atlas must import at {Width}x{Height}, with one mip and a WebGL RG16 override.");
        return atlas;
    }

    static void WriteAtomically(string path, byte[] contents)
    {
        var temporary = Path.Combine(Path.GetDirectoryName(path), $".expo-shadow-{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllBytes(temporary, contents);
            if (File.Exists(path))
                File.Replace(temporary, path, null);
            else
                File.Move(temporary, path);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    static void RestoreFile(string path, byte[] contents)
    {
        if (contents == null)
            File.Delete(path);
        else
            WriteAtomically(path, contents);
    }

    static bool IsBakeEligible(MeshRenderer renderer)
    {
        if (!renderer.enabled || renderer.forceRenderingOff || renderer.shadowCastingMode == ShadowCastingMode.Off ||
            (GameObjectUtility.GetStaticEditorFlags(renderer.gameObject) & StaticEditorFlags.ContributeGI) == 0 ||
            renderer.GetComponentInParent<MovingFloor>())
            return false;
        var materials = renderer.sharedMaterials;
        return materials.Length > 0 && materials.All(material => material && material.shader &&
            material.renderQueue < (int)RenderQueue.AlphaTest && !material.IsKeywordEnabled("_ALPHATEST_ON") &&
            !material.shader.name.Contains("Flag", StringComparison.OrdinalIgnoreCase));
    }


    static Texture2D Bake(Renderer[] casters, Vector3 lightForward,
        out Vector4 u, out Vector4 v, out Vector4 depth, out Renderer[] bakedCasters)
    {
        if (lightForward.sqrMagnitude < 0.00001f)
            throw new ArgumentException("A sun direction is required.", nameof(lightForward));
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            throw new InvalidOperationException("The offline shadow bake needs an active graphics device.");
        var shader = Shader.Find(ShaderName);
        if (!shader || !shader.isSupported)
            throw new InvalidOperationException("The offline shadow bake shader is missing or unsupported: " + ShaderName);

        var forward = lightForward.normalized;
        var referenceUp = Mathf.Abs(Vector3.Dot(forward, Vector3.up)) > 0.99f ? Vector3.forward : Vector3.up;
        var right = Vector3.Cross(referenceUp, forward).normalized;
        var up = Vector3.Cross(forward, right);
        var horizontal = Project(Coverage, right);
        var vertical = Project(Coverage, up);
        if (vertical.y - vertical.x > horizontal.y - horizontal.x)
        {
            (right, up) = (up, right);
            (horizontal, vertical) = (vertical, horizontal);
        }
        horizontal += new Vector2(-4f, 4f);
        vertical += new Vector2(-4f, 4f);

        var eligible = new List<(Mesh mesh, Matrix4x4 transform, int submesh)>();
        var baked = new HashSet<Renderer>();
        var materialCount = new HashSet<Material>();
        var castPassByMaterial = new Dictionary<Material, bool>();
        var range = Project(Coverage, forward);
        foreach (var caster in casters)
        {
            if (!(caster is MeshRenderer renderer) || !renderer.enabled || !renderer.gameObject.activeInHierarchy ||
                renderer.forceRenderingOff || renderer.shadowCastingMode == ShadowCastingMode.Off ||
                !renderer.TryGetComponent<MeshFilter>(out var filter) || !filter.sharedMesh)
                continue;
            var bounds = renderer.bounds;
            if (!Contains(horizontal, Project(bounds, right)) || !Contains(vertical, Project(bounds, up)))
                continue;

            var mesh = filter.sharedMesh;
            var materials = renderer.sharedMaterials;
            if (mesh.subMeshCount == 0 || materials.Length != mesh.subMeshCount || !baked.Add(renderer))
                continue;
            bool opaque = true;
            for (int i = 0; i < materials.Length; i++)
            {
                var material = materials[i];
                if (!material || material.renderQueue > (int)RenderQueue.GeometryLast ||
                    material.renderQueue == (int)RenderQueue.AlphaTest || material.IsKeywordEnabled("_ALPHATEST_ON") ||
                    material.GetTag("RenderType", false) == "TransparentCutout" ||
                    material.GetTag("RenderType", false) == "Transparent" ||
                    material.GetTag("DisableBatching", false) == "True" ||
                    !HasShadowPass(material, castPassByMaterial) ||
                    mesh.GetTopology(i) != MeshTopology.Triangles)
                {
                    opaque = false;
                    break;
                }
            }
            if (!opaque)
            {
                baked.Remove(renderer);
                continue;
            }
            for (int i = 0; i < materials.Length; i++)
            {
                var material = materials[i];
                materialCount.Add(material);
                eligible.Add((mesh, renderer.localToWorldMatrix, i));
            }
            var casterRange = Project(bounds, forward);
            range = new Vector2(Mathf.Min(range.x, casterRange.x), Mathf.Max(range.y, casterRange.y));
        }
        if (eligible.Count == 0)
            throw new InvalidOperationException("No eligible opaque caster triangles intersect the atlas.");

        range += new Vector2(-4f, 4f);
        u = Axis(right, horizontal);
        v = Axis(up, vertical);
        depth = Axis(forward, range);
        var materialOverride = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        var target = RenderTexture.GetTemporary(Width, Height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        var previous = RenderTexture.active;
        Texture2D texture = null;
        try
        {
            using (var command = new CommandBuffer { name = "Bake Expo static caster depth" })
            {
                command.SetRenderTarget(target);
                command.ClearRenderTarget(true, true, Color.white);
                command.SetGlobalVector("_ExpoBakeU", u);
                command.SetGlobalVector("_ExpoBakeV", v);
                command.SetGlobalVector("_ExpoBakeDepth", depth);
                foreach (var caster in eligible)
                    command.DrawMesh(caster.mesh, caster.transform, materialOverride, caster.submesh, 0);
                Graphics.ExecuteCommandBuffer(command);
            }

            texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false, true)
            {
                name = "Expo static caster depth",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            RenderTexture.active = target;
            texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, false);
            texture.Apply(false, false);

            // Readback and asset textures can use a different origin from a native render target.
            var origin = ReadClipOrigin(materialOverride);
            if (origin.r > 0.5f) u = Flip(u);
            if (origin.g > 0.5f) v = Flip(v);

            var pixels = texture.GetRawTextureData<Color32>();
            int covered = 0;
            float min = 1f, max = 0f;
            for (int i = 0; i < pixels.Length; i += 17)
            {
                var pixel = pixels[i];
                if (pixel.r == 255 && pixel.g == 255)
                    continue;
                var value = pixel.r / 255f + pixel.g / 65025f;
                min = Mathf.Min(min, value);
                max = Mathf.Max(max, value);
                covered++;
            }
            if (covered == 0)
                throw new InvalidOperationException("The depth atlas readback contained no caster samples.");
            Debug.Log($"OFFLINE SHADOW BAKE {Width}x{Height}, {baked.Count} renderers, {eligible.Count} submeshes, " +
                $"{materialCount.Count} opaque materials, {100f * covered / Mathf.Ceil(pixels.Length / 17f):F1}% sampled coverage, " +
                $"depth {min:F4} to {max:F4}, span {range.y - range.x:F1} m, readback origin ({origin.r:F2}, {origin.g:F2}).");
            bakedCasters = casters.Where(baked.Contains).Distinct().ToArray();
            return texture;
        }
        catch
        {
            if (texture) Object.DestroyImmediate(texture);
            throw;
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Object.DestroyImmediate(materialOverride);
        }
    }

    static bool HasShadowPass(Material material, Dictionary<Material, bool> decisions)
    {
        if (decisions.TryGetValue(material, out var result)) return result;
        if (!material.GetShaderPassEnabled("ShadowCaster"))
        {
            decisions.Add(material, false);
            return false;
        }
        result = material.FindPass("ShadowCaster") >= 0;
        if (!result && material.shader)
        {
            // Edit-mode material pass discovery can omit URP Lit's active player pass.
            var path = AssetDatabase.GetAssetPath(material.shader);
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(path);
            if (package != null && path.StartsWith(package.assetPath + "/", StringComparison.Ordinal))
                path = Path.Combine(package.resolvedPath, path.Substring(package.assetPath.Length + 1));
            if (Path.GetExtension(path).Equals(".shader", StringComparison.OrdinalIgnoreCase) && File.Exists(path))
            {
                var shaderSource = File.ReadAllText(path);
                result = shaderSource.Contains("\"ShadowCaster\"", StringComparison.OrdinalIgnoreCase) ||
                         shaderSource.Contains("/ShadowCaster\"", StringComparison.OrdinalIgnoreCase);
            }
        }
        decisions.Add(material, result);
        return result;
    }

    static Vector2 Project(Bounds bounds, Vector3 axis)
    {
        float center = Vector3.Dot(bounds.center, axis);
        float extent = Vector3.Dot(bounds.extents, new Vector3(Mathf.Abs(axis.x), Mathf.Abs(axis.y), Mathf.Abs(axis.z)));
        return new Vector2(center - extent, center + extent);
    }

    static bool Contains(Vector2 a, Vector2 b) => a.x <= b.x && a.y >= b.y;

    static Vector4 Axis(Vector3 normal, Vector2 limits)
    {
        float scale = 1f / (limits.y - limits.x);
        return new Vector4(normal.x * scale, normal.y * scale, normal.z * scale, -limits.x * scale);
    }

    static Vector4 Flip(Vector4 axis) => new Vector4(-axis.x, -axis.y, -axis.z, 1f - axis.w);

    static Color ReadClipOrigin(Material material)
    {
        var probe = RenderTexture.GetTemporary(4, 4, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false, true);
        var previous = RenderTexture.active;
        try
        {
            using (var command = new CommandBuffer { name = "Check offline shadow readback orientation" })
            {
                command.SetRenderTarget(probe);
                command.ClearRenderTarget(false, true, Color.clear);
                command.DrawProcedural(Matrix4x4.identity, material, 1, MeshTopology.Triangles, 3);
                Graphics.ExecuteCommandBuffer(command);
            }
            RenderTexture.active = probe;
            texture.ReadPixels(new Rect(0, 0, 4, 4), 0, 0, false);
            return texture.GetPixel(0, 0);
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(probe);
            Object.DestroyImmediate(texture);
        }
    }
}
