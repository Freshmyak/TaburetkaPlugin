namespace StoolPlugin
{
    using System;
    using System.Windows.Forms;

    /// <summary>
    /// Точка входа приложения.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запускает главную форму плагина.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
