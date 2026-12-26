using UnityEngine;

namespace G24
{
    /// <summary>Structured, filterable diagnostics for AR placement troubleshooting.</summary>
    public static class PlacementDiagnostics
    {
        public const string Tag = "G24_AR";

        public static void LogPlacement(Vector3 position)
        {
            if (!PlacementValidator.IsValidPlacement(position))
            {
                Debug.LogWarning($"[{Tag}] Invalid placement candidate: {position}. Check raycast hit and plane tracking.");
                return;
            }

            Debug.Log($"[{Tag}] Placement candidate accepted at {position}.");
        }

        public static void LogCameraUnavailable(string reason)
        {
            Debug.LogError($"[{Tag}] AR camera unavailable: {reason}. Check camera permission and AR session state.");
        }
    }
}
