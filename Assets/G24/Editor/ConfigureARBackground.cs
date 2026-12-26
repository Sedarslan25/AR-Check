#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;

namespace G24.Editor
{
    public static class ConfigureARBackground
    {
        [MenuItem("G24/Configure AR Background in URP")]
        public static void Configure()
        {
            var guids = AssetDatabase.FindAssets("t:UniversalRendererData", new[] { "Assets/Settings" });
            var configured = 0;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
                if (renderer == null) continue;
                var hasFeature = false;
                foreach (var feature in renderer.rendererFeatures)
                    if (feature is ARBackgroundRendererFeature) hasFeature = true;
                if (hasFeature) { configured++; continue; }

                var featureAsset = ScriptableObject.CreateInstance<ARBackgroundRendererFeature>();
                featureAsset.name = "AR Background Renderer Feature";
                AssetDatabase.AddObjectToAsset(featureAsset, renderer);
                renderer.rendererFeatures.Add(featureAsset);
                renderer.SetDirty();
                EditorUtility.SetDirty(renderer);
                configured++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[G24_AR] AR background feature configured on {configured} URP renderer(s).");
        }
    }
}
#endif
