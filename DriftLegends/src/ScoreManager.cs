using System;

namespace DriftLegends
{
    /// <summary>Система очков (см. GDD: ScoreManager.java).
    /// Занос даёт очки = |угол| × скорость × время; бонус за чистоту (нет столкновений).</summary>
    public class ScoreManager
    {
        public float TotalScore;
        public float DriftScore;
        public int Collisions;
        public float BestDrift;

        public void AddDrift(float driftAngle, float velocity, float dt)
        {
            float a = Math.Abs(driftAngle);
            if (a > 0.18f && Math.Abs(velocity) > 95f)
            {
                float pts = a * Math.Abs(velocity) * dt * 0.6f;
                DriftScore += pts;
                TotalScore += pts;
                if (a > BestDrift) BestDrift = a;
            }
        }

        public void OnCollision() { Collisions++; }
    }
}
