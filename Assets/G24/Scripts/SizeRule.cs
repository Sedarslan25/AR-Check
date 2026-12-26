using UnityEngine;

using System.Collections.Generic;

namespace G24
{
    public static class SizeRule
    {
        public static float Pinch(float initial, float start, float current)
        {
            if (start < 1 || current <= 0 || float.IsNaN(current) || float.IsInfinity(current)) return initial;
            return Mathf.Clamp(initial * current / start, .03f, .48f);
        }
    }

}
