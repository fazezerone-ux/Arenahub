using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DriftLegends
{
    public enum GameState { Menu, Playing, Paused, GameOver }
    public enum GameMode { FreeDrive, TimeChallenge, DriftMaster }

    /// <summary>След от шины (мирные координаты + прозрачность).</summary>
    public class Mark
    {
        public float X, Y, A;
    }

    /// <summary>Игровой цикл и конечный автомат состояний (GDD: GameLoop.java).
    /// Управляет режимами, очками, камерой и синхронизацией с вводом.</summary>
    public class Game
    {
        public int Width, Height;
        public GameState State = GameState.Menu;
        public GameMode Mode = GameMode.FreeDrive;
        public Car Car;
        public Track Track;
        public ScoreManager Score;
        public List<Mark> Marks = new List<Mark>();
        public float CameraX, CameraY;
        public float TimeLeft;
        public float Elapsed;

        public Game(int width, int height) { Width = width; Height = height; }

        public void Update(float dt, InputHandler input)
        {
            if (State == GameState.Menu)
            {
                if (input.IsPressed(Keys.D1) || input.IsPressed(Keys.NumPad1)) { Mode = GameMode.FreeDrive; StartGame(); }
                else if (input.IsPressed(Keys.D2) || input.IsPressed(Keys.NumPad2)) { Mode = GameMode.TimeChallenge; StartGame(); }
                else if (input.IsPressed(Keys.D3) || input.IsPressed(Keys.NumPad3)) { Mode = GameMode.DriftMaster; StartGame(); }
            }
            else if (State == GameState.Playing)
            {
                if (input.IsPressed(Keys.Escape)) { State = GameState.Paused; input.EndFrame(); return; }
                if (input.IsPressed(Keys.R)) { StartGame(); input.EndFrame(); return; }

                Car.Update(dt, input, Track);
                Score.AddDrift(Car.DriftAngle, Car.Velocity, dt);
                if (Car.HitObstacle) { Score.OnCollision(); Car.HitObstacle = false; }

                if (Car.IsDrifting)
                {
                    Marks.Add(new Mark { X = Car.X, Y = Car.Y, A = 170 });
                    if (Marks.Count > 1600) Marks.RemoveAt(0);
                }
                for (int i = Marks.Count - 1; i >= 0; i--)
                {
                    Marks[i].A -= dt * 45f;
                    if (Marks[i].A <= 0) Marks.RemoveAt(i);
                }

                if (Mode == GameMode.DriftMaster)
                {
                    foreach (var c in Track.Checkpoints)
                        if (!c.Reached && Physics.Dist(c.X, c.Y, Car.X, Car.Y) < 42f) c.Reached = true;
                }

                Elapsed += dt;
                if (Mode == GameMode.TimeChallenge)
                {
                    TimeLeft -= dt;
                    if (TimeLeft <= 0f) { TimeLeft = 0f; State = GameState.GameOver; }
                }

                CameraX = Car.X - Width / 2f;
                CameraY = Car.Y - Height / 2f;
            }
            else if (State == GameState.Paused)
            {
                if (input.IsPressed(Keys.Escape)) State = GameState.Playing;
                else if (input.IsPressed(Keys.Q)) State = GameState.Menu;
                else if (input.IsPressed(Keys.R)) StartGame();
            }
            else if (State == GameState.GameOver)
            {
                if (input.IsPressed(Keys.R)) StartGame();
                else if (input.IsPressed(Keys.Q) || input.IsPressed(Keys.Escape)) State = GameState.Menu;
            }
            input.EndFrame();
        }

        public void StartGame()
        {
            Car = new Car();
            Score = new ScoreManager();
            Track = new Track();
            Marks.Clear();
            Elapsed = 0f;

            var rnd = new Random(20240601);

            if (Mode == GameMode.FreeDrive)
            {
                Track.MinX = -2200f; Track.MinY = -2200f; Track.MaxX = 2200f; Track.MaxY = 2200f;
                for (int i = 0; i < 46; i++)
                    Track.Obstacles.Add(new Obstacle
                    {
                        X = (float)(rnd.NextDouble() * 4200 - 2100),
                        Y = (float)(rnd.NextDouble() * 4200 - 2100),
                        W = 38 + (float)(rnd.NextDouble() * 40),
                        H = 38 + (float)(rnd.NextDouble() * 40)
                    });
                Car.X = 0f; Car.Y = 0f;
            }
            else if (Mode == GameMode.TimeChallenge)
            {
                Track.MinX = 0f; Track.MinY = 0f; Track.MaxX = 1280f; Track.MaxY = 760f;
                Track.Obstacles.Add(new Obstacle { X = -40, Y = -40, W = 1360, H = 40 });
                Track.Obstacles.Add(new Obstacle { X = -40, Y = 760, W = 1360, H = 40 });
                Track.Obstacles.Add(new Obstacle { X = -40, Y = 0, W = 40, H = 760 });
                Track.Obstacles.Add(new Obstacle { X = 1280, Y = 0, W = 40, H = 760 });
                Track.Obstacles.Add(new Obstacle { X = 360, Y = 200, W = 60, H = 360 });
                Track.Obstacles.Add(new Obstacle { X = 860, Y = 200, W = 60, H = 360 });
                Track.Obstacles.Add(new Obstacle { X = 600, Y = 520, W = 220, H = 60 });
                Car.X = 120f; Car.Y = 380f;
                TimeLeft = 60f;
            }
            else // DriftMaster
            {
                Track.MinX = 0f; Track.MinY = 0f; Track.MaxX = 1280f; Track.MaxY = 760f;
                Track.Obstacles.Add(new Obstacle { X = -40, Y = -40, W = 1360, H = 40 });
                Track.Obstacles.Add(new Obstacle { X = -40, Y = 760, W = 1360, H = 40 });
                Track.Obstacles.Add(new Obstacle { X = -40, Y = 0, W = 40, H = 760 });
                Track.Obstacles.Add(new Obstacle { X = 1280, Y = 0, W = 40, H = 760 });
                Track.Checkpoints.Add(new Checkpoint { X = 200, Y = 180 });
                Track.Checkpoints.Add(new Checkpoint { X = 1080, Y = 180 });
                Track.Checkpoints.Add(new Checkpoint { X = 1080, Y = 580 });
                Track.Checkpoints.Add(new Checkpoint { X = 200, Y = 580 });
                Car.X = 120f; Car.Y = 380f;
            }

            CameraX = Car.X - Width / 2f;
            CameraY = Car.Y - Height / 2f;
            State = GameState.Playing;
        }
    }
}
