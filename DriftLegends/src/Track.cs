using System.Collections.Generic;

namespace DriftLegends
{
    public class Obstacle { public float X, Y, W, H; }
    public class Checkpoint { public float X, Y; public bool Reached; }

    /// <summary>Трасса (см. GDD: Track.java). Границы мира, препятствия (▓) и чекпоинты (·).</summary>
    public class Track
    {
        public float MinX, MinY, MaxX, MaxY;
        public List<Obstacle> Obstacles = new List<Obstacle>();
        public List<Checkpoint> Checkpoints = new List<Checkpoint>();

        public void ResolveCollision(Car car)
        {
            float hw = car.Width / 2f + 2f, hh = car.Height / 2f + 2f;
            foreach (var o in Obstacles)
            {
                if (car.X + hw > o.X && car.X - hw < o.X + o.W &&
                    car.Y + hh > o.Y && car.Y - hh < o.Y + o.H)
                {
                    float dxL = o.X - (car.X + hw);
                    float dxR = (car.X - hw) - (o.X + o.W);
                    float dyT = o.Y - (car.Y + hh);
                    float dyB = (car.Y - hh) - (o.Y + o.H);
                    float mx = System.Math.Max(dxL, dxR), my = System.Math.Max(dyT, dyB);
                    if (mx > my) car.X += (dxL > dxR ? dxL : dxR);
                    else car.Y += (dyT > dyB ? dyT : dyB);
                    car.Velocity *= 0.3f;
                    car.DriftAngle *= 0.3f;
                    car.HitObstacle = true;
                }
            }
        }

        public void ClampToBounds(Car car)
        {
            if (car.X < MinX) { car.X = MinX; car.Velocity *= 0.5f; }
            if (car.X > MaxX) { car.X = MaxX; car.Velocity *= 0.5f; }
            if (car.Y < MinY) { car.Y = MinY; car.Velocity *= 0.5f; }
            if (car.Y > MaxY) { car.Y = MaxY; car.Velocity *= 0.5f; }
        }
    }
}
