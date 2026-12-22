using System;
using System.Windows.Forms;

namespace DriftLegends
{
    /// <summary>Автомобиль (см. GDD: Car.java). Состояние + интеграция физики движения и дрифта.</summary>
    public class Car
    {
        public float X, Y;
        public float Angle;        // курс кузова
        public float DriftAngle;   // угол заноса (скольжение)
        public float Velocity;
        public float Width = 26f, Height = 14f;
        public bool HitObstacle;

        // --- настройки аркадной физики ---
        public const float MAX_SPEED = 430f;
        public const float MAX_REVERSE = 150f;
        public const float ENGINE = 540f;
        public const float BRAKE = 720f;
        public const float TURN_RATE = 3.3f;
        public const float DRIFT_RATE = 2.8f;
        public const float DRIFT_THRESHOLD = 95f;
        public const float MAX_DRIFT = 0.95f; // радианы

        public float Heading => Angle + DriftAngle;
        public bool IsDrifting => Math.Abs(DriftAngle) > 0.18f && Math.Abs(Velocity) > DRIFT_THRESHOLD;

        public void Update(float dt, InputHandler input, Track track)
        {
            float accel = 0f;
            if (input.IsDown(Keys.W) || input.IsDown(Keys.Up)) accel += ENGINE;
            if (input.IsDown(Keys.S) || input.IsDown(Keys.Down)) accel -= BRAKE;
            Velocity += accel * dt;
            Velocity *= (float)Math.Pow(Physics.DRAG_PER_FRAME, dt * 60f);
            Velocity = Physics.Clamp(Velocity, -MAX_REVERSE, MAX_SPEED);

            float steer = (input.IsDown(Keys.A) || input.IsDown(Keys.Left) ? -1f : 0f)
                        + (input.IsDown(Keys.D) || input.IsDown(Keys.Right) ? 1f : 0f);
            float speedFactor = Math.Min(Math.Abs(Velocity) / MAX_SPEED, 1f);
            Angle += steer * TURN_RATE * speedFactor * dt * (Velocity >= 0f ? 1f : -1f);

            bool handbrake = input.IsDown(Keys.Space);
            if (handbrake && Math.Abs(Velocity) > DRIFT_THRESHOLD)
            {
                DriftAngle += steer * DRIFT_RATE * speedFactor * dt;
                Velocity *= (float)Math.Pow(0.985f, dt * 60f);
            }
            else
            {
                DriftAngle *= (float)Math.Pow(Physics.DRIFT_DECAY, dt * 60f);
            }
            DriftAngle = Physics.Clamp(DriftAngle, -MAX_DRIFT, MAX_DRIFT);

            float heading = Angle + DriftAngle;
            X += (float)Math.Cos(heading) * Velocity * dt;
            Y += (float)Math.Sin(heading) * Velocity * dt;

            track.ResolveCollision(this);
            track.ClampToBounds(this);
        }
    }
}
