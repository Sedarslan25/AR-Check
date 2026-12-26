using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace G24
{
    /// <summary>Tap a detected AR plane to place a visible marker.</summary>
    public sealed partial class ARRaycastPlacement : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject placementPrefab;
        private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();
        private ARPlaneManager planeManager;
        private string lastResult = "Telefonu yavaşça hareket ettir. Bir yüzey bulunca üzerine dokun.";
        private int tapCount;
        private int placementCount;

        private void Awake()
        {
            tint = new MaterialPropertyBlock();
            planeManager = GetComponent<ARPlaneManager>();
            frames = FindFirstObjectByType<ARCameraFrameDiagnostics>();
        }

        private void Update()
        {
            if (page == View.Camera && !paused && Application.isFocused)
            {
                stats.Tick(Time.unscaledDeltaTime,planeManager && planeManager.trackables.count>0);
                CheckSignals();
            }
            else stats.Pause();
            if (!TryGetPlacementInput(out var screenPosition))
                return;

            if (HandlePanel(screenPosition) || Pick(screenPosition)) return;
            if (raycastManager == null)
            {
                lastResult = "HATA: Raycast Manager bağlı değil.";
                PlacementDiagnostics.LogCameraUnavailable("ARRaycastManager is not assigned");
                return;
            }

            tapCount++;
            dirty=true;
            attempt = LabIssue.None;
            if (!raycastManager.Raycast(screenPosition, Hits, TrackableType.PlaneWithinPolygon)
                || Hits.Count == 0)
            {
                attempt = LabIssue.Miss; nextCheck=0; CheckSignals();
                lastResult = "Bu dokunuşta küp yerleşmedi.";
                Debug.LogWarning($"[{PlacementDiagnostics.Tag}] No tracked plane hit. Move device slowly and scan a textured surface.");
                return;
            }

            var pose = Hits[0].pose;
            if (!PlacementValidator.IsFiniteHit(pose.position))
            {
                attempt = LabIssue.Position; nextCheck=0; CheckSignals();
                lastResult = "Konum doğrulanamadı.";
                Debug.LogWarning("[G24_AR] Geçersiz koordinat");
                return;
            }

            if (placementPrefab == null)
            {
                lastResult = "HATA: Nesne şablonu eksik.";
                Debug.LogError($"[{PlacementDiagnostics.Tag}] Assign a placement prefab in the Inspector.");
                return;
            }

            Place(pose);
            placementCount++;
            stats.Counts[shape]++;
            lastResult = $"{shapes[shape]} yerleştirildi. İki parmakla boyutlandır.";
            Debug.Log($"[G24_AR] Nesne {placementCount} • {pose.position}");
        }

    }
}
