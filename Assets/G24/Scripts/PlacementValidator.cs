using UnityEngine;

namespace G24
{
    /// <summary>Small, deterministic rules used by the AR placement flow and edit-mode tests.</summary>
    public static class PlacementValidator
    {
        public static bool IsFiniteHit(Vector3 p) => IsFinite(p.x) && IsFinite(p.y) && IsFinite(p.z);

        public static bool IsValidPlacement(Vector3 position, float minimumHeight = 0f)
        {
            return IsFinite(position.x) && IsFinite(position.y) && IsFinite(position.z)
                && position.y >= minimumHeight;
        }

        public static Vector3 ClampToFloor(Vector3 position, float floorHeight = 0f)
        {
            position.y = Mathf.Max(position.y, floorHeight);
            return position;
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}

