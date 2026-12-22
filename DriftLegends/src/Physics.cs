using System;

namespace DriftLegends
{
    /// <summary>Физический движок (см. GDD: Physics.java). Только стандартная математика .NET.</summary>
    public static class Physics
    {
        public const float DRAG_PER_FRAME = 0.992f; // затухание скорости
        public const float DRIFT_DECAY = 0.90f;     // затухание заноса

        public static float Clamp(float v, float lo, float hi) => v < lo ? lo : (v > hi ? hi : v);
        public static float ToDegrees(float rad) => rad * 180f / (float)Math.PI;

        public static float Dist(float x1, float y1, float x2, float y2)
        {
            float dx = x1 - x2, dy = y1 - y2;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
