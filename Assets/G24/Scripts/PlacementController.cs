using UnityEngine;

namespace G24
{
    /// <summary>Places a selected object at a supplied AR raycast hit after validating it.</summary>
    public sealed class PlacementController : MonoBehaviour
    {
        [SerializeField] private GameObject placedObject;

        public bool TryPlace(Vector3 raycastHitPosition)
        {
            PlacementDiagnostics.LogPlacement(raycastHitPosition);
            if (placedObject == null)
            {
                Debug.LogError($"[{PlacementDiagnostics.Tag}] No placement prefab assigned.");
                return false;
            }

            if (!PlacementValidator.IsValidPlacement(raycastHitPosition))
                return false;

            placedObject.transform.position = raycastHitPosition;
            return true;
        }
    }
}
