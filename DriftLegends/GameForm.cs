using System;
using System.Drawing;
using System.Windows.Forms;

namespace DriftLegends
{
    /// <summary>Окно игры: двойная буферизация, ввод с клавиатуры, игровой цикл на Timer (~60 FPS).</summary>
    public class GameForm : Form
    {
        private readonly Game game;
        private readonly InputHandler input;
        private readonly Timer timer;
        private DateTime last;

        public GameForm()
        {
            DoubleBuffered = true;
            KeyPreview = true;
            Text = "Drift Legends 2.5D (Lite)";
            ClientSize = new Size(960, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(18, 20, 26);

            game = new Game(ClientSize.Width, ClientSize.Height);
            input = new InputHandler();

            Paint += (s, e) => Renderer.Draw(e.Graphics, game);
            KeyDown += (s, e) => input.Set(e.KeyCode, true);
            KeyUp += (s, e) => input.Set(e.KeyCode, false);

            timer = new Timer { Interval = 16 };
            timer.Tick += (s, e) =>
            {
                DateTime now = DateTime.Now;
                float dt = (float)(now - last).TotalSeconds;
                last = now;
                if (dt > 0.05f) dt = 0.05f;
                if (dt < 0f) dt = 0f;
                game.Update(dt, input);
                Invalidate();
            };

            Load += (s, e) => { last = DateTime.Now; timer.Start(); };
            Shown += (s, e) => Focus();
        }
    }
}
