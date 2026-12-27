namespace StressTesting
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Text;

    /// <summary>
    /// Точка входа программы нагрузочного тестирования.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запускает серию построений. Ноль снимает лимит.
        /// </summary>
        /// <param name="args">Количество и необязательный режим keep.</param>
        [STAThread]
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int count = 10;
            if (args.Length > 2
                || (args.Length == 2 && args[1] != "keep")
                || (args.Length > 0 && !int.TryParse(
                    args[0], NumberStyles.None, CultureInfo.InvariantCulture, out count)))
            {
                Console.WriteLine("StressTesting.exe [число] [keep]");
                Environment.ExitCode = 2;
                return;
            }

            bool keepOpen = args.Length == 2;
            string name = DateTime.Now.ToString(
                "yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
            string logPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                name + (keepOpen ? "_keep.txt" : "_close.txt"));
            Console.WriteLine(logPath);
            new StressTestRunner().Run(count, logPath, keepOpen);
        }
    }
}
