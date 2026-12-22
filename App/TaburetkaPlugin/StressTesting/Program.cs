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
        /// Аргумент командной строки с числом итераций.
        /// Ноль означает бесконечный цикл.
        /// </summary>
        private const int MaxIterationsArgument = 0;

        /// <summary>
        /// Имя файла с результатами тестирования.
        /// </summary>
        private const string LogFileName = "log.txt";

        /// <summary>
        /// Запускает нагрузочное тестирование.
        /// </summary>
        /// <param name="args">
        /// Необязательное число итераций; 0 — без ограничения.
        /// </param>
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int maxIterations = ReadMaxIterations(args);
            string logPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                LogFileName);

            var runner = new StressTestRunner();
            runner.Run(maxIterations, logPath);
        }

        /// <summary>
        /// Разбирает первый аргумент командной строки.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        /// <returns>Число итераций или 0 (без ограничения).</returns>
        private static int ReadMaxIterations(string[] args)
        {
            if (args == null || args.Length <= MaxIterationsArgument)
            {
                return 0;
            }

            if (int.TryParse(
                args[MaxIterationsArgument],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int value)
                && value > 0)
            {
                return value;
            }

            return 0;
        }
    }
}
