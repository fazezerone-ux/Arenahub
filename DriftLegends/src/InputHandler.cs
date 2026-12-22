using System.Collections.Generic;
using System.Windows.Forms;

namespace DriftLegends
{
    /// <summary>Обработка ввода (см. GDD: InputHandler.cs).
    /// Хранит удерживаемые клавиши и фиксирует момент нажатия (edge) для меню/паузы.</summary>
    public class InputHandler
    {
        private readonly HashSet<Keys> down = new HashSet<Keys>();
        private readonly HashSet<Keys> pressed = new HashSet<Keys>();

        public void Set(Keys key, bool isDown)
        {
            if (isDown)
            {
                if (!down.Contains(key)) pressed.Add(key);
                down.Add(key);
            }
            else
            {
                down.Remove(key);
            }
        }

        public bool IsDown(Keys key) => down.Contains(key);
        public bool IsPressed(Keys key) => pressed.Contains(key);
        public void EndFrame() => pressed.Clear();
    }
}
