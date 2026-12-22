using System;
using System.Drawing;
using System.Windows.Forms;

namespace DriftLegends
{
    /// <summary>Отрисовка (см. GDD: Renderer.java). Только GDI+ из стандартной библиотеки.</summary>
    public static class Renderer
    {
        private static readonly Font HudFont = new Font("Consolas", 12, FontStyle.Bold);
        private static readonly Font TitleFont = new Font("Segoe UI", 34, FontStyle.Bold);
        private static readonly Font MenuFont = new Font("Segoe UI", 16, FontStyle.Regular);

        public static void Draw(Graphics g, Game game)
        {
            int w = game.Width, h = game.Height;
            g.Clear(Color.FromArgb(18, 20, 26));

            if (game.State == GameState.Menu)
            {
                DrawMenu(g, w, h);
                return;
            }

            float camX = game.CameraX, camY = game.CameraY;

            // сетка мира (для ощущения движения)
            int grid = 64;
            int startX = (int)(Math.Floor(camX / grid) * grid);
            int startY = (int)(Math.Floor(camY / grid) * grid);
            using (var gridPen = new Pen(Color.FromArgb(30, 33, 42)))
            {
                for (int x = startX; x < camX + w; x += grid)
                    g.DrawLine(gridPen, x - camX, 0, x - camX, h);
                for (int y = startY; y < camY + h; y += grid)
                    g.DrawLine(gridPen, 0, y - camY, w, y - camY);
            }

            // следы шин
            foreach (var m in game.Marks)
            {
                int a = (int)Math.Max(0, Math.Min(255, m.A));
                using (var b = new SolidBrush(Color.FromArgb(a, 35, 37, 45)))
                    g.FillEllipse(b, m.X - camX - 3, m.Y - camY - 3, 6, 6);
            }

            // препятствия (▓)
            foreach (var o in game.Track.Obstacles)
            {
                int sx = (int)(o.X - camX), sy = (int)(o.Y - camY);
                g.FillRectangle(Brushes.DimGray, sx, sy, (int)o.W, (int)o.H);
                g.DrawRectangle(Pens.Gray, sx, sy, (int)o.W, (int)o.H);
            }

            // чекпоинты (·)
            foreach (var c in game.Track.Checkpoints)
            {
                int sx = (int)(c.X - camX), sy = (int)(c.Y - camY);
                g.FillEllipse(c.Reached ? Brushes.SeaGreen : Brushes.WhiteSmoke, sx - 10, sy - 10, 20, 20);
            }

            DrawCar(g, game, camX, camY);
            DrawHud(g, game);

            if (game.State == GameState.Paused)
                DrawCenter(g, w, h, "ПАУЗА", "Esc — продолжить    R — заново    Q — меню");
            else if (game.State == GameState.GameOver)
                DrawGameOver(g, game, w, h);
        }

        static void DrawCar(Graphics g, Game game, float camX, float camY)
        {
            var c = game.Car;
            float sx = c.X - camX, sy = c.Y - camY;
            float cos = (float)Math.Cos(c.Heading), sin = (float)Math.Sin(c.Heading);
            float hw = c.Width / 2f, hh = c.Height / 2f;

            var local = new[]
            {
                new PointF(-hw, -hh), new PointF(hw, -hh),
                new PointF(hw, hh),   new PointF(-hw, hh)
            };
            var pts = new PointF[4];
            for (int i = 0; i < 4; i++)
            {
                float lx = local[i].X, ly = local[i].Y;
                pts[i] = new PointF(sx + lx * cos - ly * sin, sy + lx * sin + ly * cos);
            }
            g.FillPolygon(c.IsDrifting ? Brushes.OrangeRed : Brushes.Crimson, pts);

            // «нос» машины
            float nx = sx + cos * hw, ny = sy + sin * hw;
            g.FillEllipse(Brushes.Yellow, nx - 3, ny - 3, 6, 6);
        }

        static void DrawHud(Graphics g, Game game)
        {
            using (var sb = new SolidBrush(Color.FromArgb(230, 235, 245)))
            {
                string mode = game.Mode == GameMode.FreeDrive ? "FREE DRIVE"
                            : (game.Mode == GameMode.TimeChallenge ? "TIME CHALLENGE" : "DRIFT MASTER");
                g.DrawString(mode, HudFont, sb, 12, 10);
                g.DrawString($"Очки: {game.Score.TotalScore:0}", HudFont, sb, 12, 30);
                g.DrawString($"Скорость: {Math.Abs(game.Car.Velocity):0}", HudFont, sb, 12, 50);

                if (game.Mode == GameMode.TimeChallenge)
                    g.DrawString($"Время: {game.TimeLeft:0.0}", HudFont, sb, 12, 70);
                else if (game.Mode == GameMode.DriftMaster)
                {
                    int reached = 0;
                    foreach (var c in game.Track.Checkpoints) if (c.Reached) reached++;
                    g.DrawString($"Чекпоинты: {reached}/{game.Track.Checkpoints.Count}", HudFont, sb, 12, 70);
                }

                float drift = Math.Abs(game.Car.DriftAngle) / Car.MAX_DRIFT;
                g.DrawString($"Дрифт: {(drift * 100):0}%", HudFont, sb, 12, 90);
                g.DrawString($"Лучший занос: {game.Score.BestDrift:0.00} рад", HudFont, sb, 12, 110);
            }
        }

        static void DrawMenu(Graphics g, int w, int h)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(180, 10, 12, 18)), 0, 0, w, h);
            g.DrawString("DRIFT LEGENDS 2.5D", TitleFont, new SolidBrush(Color.FromArgb(240, 245, 255)), w / 2 - 280, 110);
            using (var lite = new Font("Segoe UI", 20, FontStyle.Bold))
                g.DrawString("LITE", lite, Brushes.OrangeRed, w / 2 + 230, 132);

            var m = new SolidBrush(Color.FromArgb(210, 215, 225));
            g.DrawString("1 — Free Drive    (бесконечная площадка, практика дрифта)", MenuFont, m, w / 2 - 260, 280);
            g.DrawString("2 — Time Challenge   (набери 2000 очков за 60 сек)", MenuFont, m, w / 2 - 260, 320);
            g.DrawString("3 — Drift Master   (пройди все чекпоинты в заносе)", MenuFont, m, w / 2 - 260, 360);
            g.DrawString("Управление:  W/↑ газ · S/↓ тормоз · A/← влево · D/→ вправо · Space ручник (дрифт)",
                MenuFont, new SolidBrush(Color.Gray), w / 2 - 320, 440);
            g.DrawString("Выбери режим цифрой 1 / 2 / 3", MenuFont, new SolidBrush(Color.Orange), w / 2 - 170, 500);
            m.Dispose();
        }

        static void DrawCenter(Graphics g, int w, int h, string title, string sub)
        {
            using (var dim = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillRectangle(dim, 0, 0, w, h);
                g.DrawString(title, TitleFont, Brushes.White, w / 2 - 120, h / 2 - 60);
                g.DrawString(sub, MenuFont, new SolidBrush(Color.LightGray), w / 2 - 300, h / 2 + 10);
            }
        }

        static void DrawGameOver(Graphics g, Game game, int w, int h)
        {
            using (var dim = new SolidBrush(Color.FromArgb(170, 0, 0, 0)))
            {
                g.FillRectangle(dim, 0, 0, w, h);
                g.DrawString("ФИНИШ", TitleFont, Brushes.White, w / 2 - 110, h / 2 - 80);
                g.DrawString($"Очки: {game.Score.TotalScore:0}", MenuFont, Brushes.White, w / 2 - 80, h / 2 - 10);
                if (game.Mode == GameMode.TimeChallenge)
                    g.DrawString(game.Score.TotalScore >= 2000 ? "Цель достигнута! 🏆" : "Не хватило очков 😢",
                        MenuFont, new SolidBrush(Color.Orange), w / 2 - 170, h / 2 + 30);
                g.DrawString("R — заново    Q/Esc — меню", MenuFont, new SolidBrush(Color.LightGray), w / 2 - 200, h / 2 + 70);
            }
        }
    }
}
