using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace G24
{
    /// <summary>Reports whether AR Foundation is receiving camera frames in a filterable log.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ARCameraManager))]
    public sealed class ARCameraFrameDiagnostics : MonoBehaviour
    {
        private ARCameraManager cameraManager;
        private ARCameraBackground cameraBackground;
        private ARPlaneManager planeManager;
        private int receivedFrames;
        private bool reported;
        public int FrameCount => receivedFrames;
        private float lastFrame;
        public bool Live => receivedFrames > 0 && Time.realtimeSinceStartup - lastFrame < 1.5f;

        private void Awake()
        {
            cameraManager = GetComponent<ARCameraManager>();
            cameraBackground = GetComponent<ARCameraBackground>();
            planeManager = GetComponentInParent<ARPlaneManager>();
        }

        private void OnEnable()
        {
            if (cameraManager == null) cameraManager = GetComponent<ARCameraManager>();
            if (planeManager == null) planeManager = GetComponentInParent<ARPlaneManager>();
            if (cameraManager != null) cameraManager.frameReceived += OnFrameReceived;
            ARSession.stateChanged += OnSessionStateChanged;
            Invoke(nameof(ReportStatus), 3f);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(ReportStatus));
            if (cameraManager != null) cameraManager.frameReceived -= OnFrameReceived;
            ARSession.stateChanged -= OnSessionStateChanged;
        }

        private static void OnSessionStateChanged(ARSessionStateChangedEventArgs args)
        {
            var permission = GetCameraPermissionStatus();
            var message = $"[{PlacementDiagnostics.Tag}] AR session state: {args.state}; "
                + $"not tracking reason: {ARSession.notTrackingReason}; camera permission: {permission}.";

            if (args.state == ARSessionState.Unsupported || args.state == ARSessionState.None)
                Debug.LogError(message);
            else
                Debug.Log(message);
        }

        private void OnFrameReceived(ARCameraFrameEventArgs _)
        {
            receivedFrames++;
            lastFrame = Time.realtimeSinceStartup;
        }

        private void ReportStatus()
        {
            if (reported) return;
            reported = true;

            var backgroundEnabled = cameraBackground != null && cameraBackground.backgroundRenderingEnabled;
            var materialName = cameraBackground != null && cameraBackground.material != null
                ? cameraBackground.material.name
                : "none";
            var camera = GetComponent<Camera>();
            var cameraPose = camera != null
                ? $"camera position: {camera.transform.position}; rotation: {camera.transform.eulerAngles}"
                : "camera component: missing";
            var cameraTexture = cameraBackground != null && cameraBackground.material != null
                ? cameraBackground.material.GetTexture("_TextureSingle")
                : null;
            var textureInfo = cameraTexture != null
                ? $"simulation texture: {cameraTexture.name} ({cameraTexture.width}x{cameraTexture.height})"
                : "simulation texture: none";
            var planeInfo = planeManager != null
                ? $"plane mode: {planeManager.currentDetectionMode}; tracked planes: {planeManager.trackables.count}"
                : "plane manager: missing";
            var sessionInfo = $"session state: {ARSession.state}; not tracking reason: {ARSession.notTrackingReason}; "
                + $"camera permission: {GetCameraPermissionStatus()}";

            var message = $"[{PlacementDiagnostics.Tag}] AR camera frames received: {receivedFrames}; "
                + $"background enabled: {backgroundEnabled}; material: {materialName}; "
                + $"{textureInfo}; {planeInfo}; {sessionInfo}; {cameraPose}.";
            if (receivedFrames == 0)
                Debug.LogWarning(message + " Check that the XR Simulation provider and environment are active.");
            else
                Debug.Log(message);
        }

        private static string GetCameraPermissionStatus()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return UnityEngine.Android.Permission.HasUserAuthorizedPermission(
                UnityEngine.Android.Permission.Camera) ? "granted" : "not granted";
#else
            return "not checked in Editor";
#endif
        }
    }
}

