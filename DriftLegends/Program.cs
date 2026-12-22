using System;
using System.Windows.Forms;

namespace DriftLegends
{
    /// <summary>Точка входа (см. GDD: Main.cs).</summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GameForm());
        }
    }
}
