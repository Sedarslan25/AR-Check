#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using Unity.XR.CoreUtils;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;
using UnityEngine.XR.ARSubsystems;

namespace G24.Editor
{
    public static class G24SceneBuilder
    {
        [MenuItem("G24/Configure Android ARCore")]
        public static void ConfigureAndroidARCore()
        {
            var androidSettings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            var manager = androidSettings != null ? androidSettings.Manager : null;
            if (manager == null)
            {
                Debug.LogError("[G24_AR] Android XR Manager settings are missing.");
                return;
            }

            manager.automaticLoading = true;
            manager.automaticRunning = true;
            var hasARCoreLoader = false;
            foreach (var loader in manager.activeLoaders)
            {
                if (loader != null && loader.GetType().FullName == "UnityEngine.XR.ARCore.ARCoreLoader")
                {
                    hasARCoreLoader = true;
                    break;
                }
            }

            if (!hasARCoreLoader && !XRPackageMetadataStore.AssignLoader(
                    manager, "UnityEngine.XR.ARCore.ARCoreLoader", BuildTargetGroup.Android))
            {
                Debug.LogError("[G24_AR] Could not assign ARCoreLoader to Android XR settings.");
                return;
            }

            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(androidSettings);
            AssetDatabase.SaveAssets();
            Debug.Log("[G24_AR] Android ARCoreLoader is assigned and configured to load/run automatically.");
        }

        [MenuItem("G24/Build Android ARCore Fix APK")]
        public static void BuildAndroidARCoreFixApk()
        {
            ConfigureAndroidARCore();
            var manager = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android)?.Manager;
            if (manager == null || manager.activeLoaders.Count == 0 || !manager.automaticLoading || !manager.automaticRunning)
            {
                Debug.LogError("[G24_AR] Android ARCore settings are incomplete; APK build was cancelled.");
                return;
            }

            var scenes = System.Array.FindAll(EditorBuildSettings.scenes, scene => scene.enabled);
            var outputPath = System.IO.Path.GetFullPath("AR-Check-1.1.3.apk");
            var options = new BuildPlayerOptions
            {
                scenes = System.Array.ConvertAll(scenes, scene => scene.path),
                locationPathName = outputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/G24/G24Icon.png");
            if (!icon) throw new BuildFailedException("G24 icon missing");
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new Texture2D[]{icon});
            PlayerSettings.bundleVersion = "1.1.3";
            PlayerSettings.Android.bundleVersionCode = System.Math.Max(12, PlayerSettings.Android.bundleVersionCode + 1);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            // ARCore with Vulkan needs Android 10+ when AR is Required. Keep the
            // project's existing API 25 support by building this mobile demo with GLES3.
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"[G24_AR] Android build failed: {report.summary.result}");
                return;
            }

            Debug.Log($"[G24_AR] ARCore fix APK built: {outputPath} ({report.summary.totalSize} bytes).");
        }

        [MenuItem("G24/Build AR Demo Scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sessionObject = new GameObject("AR Session");
            sessionObject.AddComponent<ARSession>();

            var xrOriginObject = new GameObject("XR Origin");
            var cameraOffset = new GameObject("Camera Offset");
            cameraOffset.transform.SetParent(xrOriginObject.transform, false);
            var cameraObject = new GameObject("AR Camera");
            cameraObject.transform.SetParent(cameraOffset.transform, false);
            var camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.Color;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 20f;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<ARCameraManager>();
            cameraObject.AddComponent<ARCameraBackground>();
            cameraObject.AddComponent<ARCameraFrameDiagnostics>();
            AddSimulationPoseDriver(cameraObject);

            var origin = xrOriginObject.AddComponent<XROrigin>();
            origin.Camera = camera;
            origin.CameraFloorOffsetObject = cameraOffset;
            origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
            origin.CameraYOffset = 0f;
            cameraOffset.transform.localPosition = Vector3.zero;
            xrOriginObject.AddComponent<ARInputManager>();
            xrOriginObject.AddComponent<ARPlaneManager>();
            var raycastManager = xrOriginObject.AddComponent<ARRaycastManager>();
            var placer = xrOriginObject.AddComponent<ARRaycastPlacement>();

            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "G24 Placement Marker";
            marker.transform.localScale = Vector3.one * 0.12f;
            var prefabPath = "Assets/G24/Prefabs/G24PlacementMarker.prefab";
            System.IO.Directory.CreateDirectory("Assets/G24/Prefabs");
            PrefabUtility.SaveAsPrefabAsset(marker, prefabPath);
            Object.DestroyImmediate(marker);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var serialized = new SerializedObject(placer);
            serialized.FindProperty("raycastManager").objectReferenceValue = raycastManager;
            serialized.FindProperty("placementPrefab").objectReferenceValue = prefab;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/G24_AR_Demo.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/G24_AR_Demo.unity", true) };
            Selection.activeGameObject = xrOriginObject;
            Debug.Log("[G24_AR] Demo scene created. Scan a plane, then tap or click to place a cube.");
        }

        [MenuItem("G24/Fix Simulation Camera Tracking")]
        public static void FixSimulationCameraTracking()
        {
            ApplyTrackingFixToActiveScene();
        }

        // Also callable with Unity's -executeMethod in batch mode to update the saved demo scene.
        public static void ApplyFixToDemoScene()
        {
            const string scenePath = "Assets/Scenes/G24_AR_Demo.unity";
            if (!System.IO.File.Exists(scenePath))
            {
                Debug.LogError($"[G24_AR] Demo scene not found: {scenePath}");
                return;
            }

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            ApplyTrackingFixToActiveScene();
        }

        private static void ApplyTrackingFixToActiveScene()
        {
            var origin = Object.FindFirstObjectByType<XROrigin>();
            var camera = origin != null && origin.Camera != null
                ? origin.Camera
                : GameObject.FindGameObjectWithTag("MainCamera")?.GetComponent<Camera>();
            if (camera == null) camera = Object.FindFirstObjectByType<Camera>();
            if (camera == null) { Debug.LogError("[G24_AR] No camera found in the open scene."); return; }
            camera.clearFlags = CameraClearFlags.Color;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 20f;
            AddSimulationPoseDriver(camera.gameObject);
            if (origin != null)
            {
                origin.CameraYOffset = 0f;
                if (origin.CameraFloorOffsetObject != null)
                    origin.CameraFloorOffsetObject.transform.localPosition = Vector3.zero;
                if (origin.GetComponent<ARInputManager>() == null)
                    origin.gameObject.AddComponent<ARInputManager>();
            }
            if (camera.GetComponent<ARCameraFrameDiagnostics>() == null)
                camera.gameObject.AddComponent<ARCameraFrameDiagnostics>();
            if (origin != null) origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[G24_AR] AR Input Manager and simulation pose driver added; Device mode camera offset set to zero.");
        }

        private static void AddSimulationPoseDriver(GameObject cameraObject)
        {
            var driver = cameraObject.GetComponent<TrackedPoseDriver>();
            if (driver == null) driver = cameraObject.AddComponent<TrackedPoseDriver>();
            var position = new InputAction("Position", InputActionType.Value, "<XRHMD>/centerEyePosition", expectedControlType: "Vector3");
            position.AddBinding("<HandheldARInputDevice>/devicePosition");
            var rotation = new InputAction("Rotation", InputActionType.Value, "<XRHMD>/centerEyeRotation", expectedControlType: "Quaternion");
            rotation.AddBinding("<HandheldARInputDevice>/deviceRotation");
            driver.positionInput = new InputActionProperty(position);
            driver.rotationInput = new InputActionProperty(rotation);
        }
    }
}
#endif
