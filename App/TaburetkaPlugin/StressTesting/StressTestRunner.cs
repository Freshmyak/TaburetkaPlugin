namespace StressTesting
{
    using System;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Text;
    using Core;
    using Microsoft.VisualBasic.Devices;
    using Wrapper;

    /// <summary>
    /// Выполняет циклическое построение модели и записывает
    /// метрики ОЗУ и процессора в файл журнала.
    /// По умолчанию закрывает каждую построенную модель.
    /// </summary>
    public class StressTestRunner
    {
        /// <summary>
        /// Количество байтов в одном гигабайте.
        /// </summary>
        private const double BytesInGigabyte = 1073741824.0;

        /// <summary>
        /// Миллисекунд в одной секунде.
        /// </summary>
        private const double MillisecondsInSecond = 1000.0;

        /// <summary>
        /// Формат записи времени итерации, с.
        /// </summary>
        private const string ElapsedFormat = "F3";

        /// <summary>
        /// Формат записи памяти, ГБ.
        /// </summary>
        private const string MemoryFormat = "F4";

        /// <summary>
        /// Формат записи загрузки процессора, %.
        /// </summary>
        private const string CpuFormat = "F1";

        /// <summary>
        /// Заголовок столбцов файла журнала.
        /// </summary>
        private const string LogHeader =
            "# Итерация\tВремя, с\tЗанятая ОЗУ, ГБ\t"
            + "Свободная ОЗУ, ГБ\tЦП, %\tКОМПАС (рабочий набор), ГБ";

        /// <summary>
        /// Запускает цикл построения моделей до исчерпания
        /// ресурсов ПК или до заданного числа итераций.
        /// </summary>
        /// <param name="maxIterations">
        /// Максимальное число итераций; 0 — без ограничения.
        /// </param>
        /// <param name="logPath">Путь к файлу журнала.</param>
        /// <param name="keepOpen">Оставлять документы открытыми.</param>
        public void Run(int maxIterations, string logPath, bool keepOpen)
        {
            var builder = new StoolBuilder();
            var parameters = new StoolParameters();
            var stopwatch = new Stopwatch();
            var computerInfo = new ComputerInfo();
            using var cpuCounter = CreateCpuCounter();
            var duration = Stopwatch.StartNew();
            int iteration = 0;
            int lastSuccessfulIteration = 0;

            using (var writer = new StreamWriter(
                logPath,
                false,
                Encoding.UTF8))
            {
                WriteStartInfo(writer, maxIterations, keepOpen);

                try
                {
                    while (maxIterations <= 0
                        || iteration < maxIterations)
                    {
                        if (duration.Elapsed.TotalHours >= 5
                            || GetFreeMemoryGb(computerInfo) < 3
                            || File.Exists(logPath + ".stop"))
                        {
                            string reason = duration.Elapsed.TotalHours >= 5
                                ? "лимит времени 5 ч"
                                : File.Exists(logPath + ".stop")
                                    ? "остановка оператором"
                                    : "свободно менее 3 ГБ";
                            writer.WriteLine(
                                "# Завершение: {0}, итераций {1}, время {2}",
                                reason,
                                lastSuccessfulIteration,
                                duration.Elapsed);
                            return;
                        }

                        iteration++;
                        double elapsedSeconds = BuildAndMeasure(
                            builder,
                            parameters,
                            stopwatch);
                        if (!keepOpen)
                        {
                            builder.CloseDocument();
                        }

                        double usedMemory = GetUsedMemoryGb(
                            computerInfo);
                        double freeMemory = GetFreeMemoryGb(
                            computerInfo);
                        double cpuLoad = ReadCpuLoad(cpuCounter);
                        WriteIteration(
                            writer,
                            iteration,
                            elapsedSeconds,
                            usedMemory,
                            freeMemory,
                            cpuLoad);
                        lastSuccessfulIteration = iteration;
                        Console.WriteLine(
                            "Итерация {0}: {1:F3} с, ОЗУ {2:F3} ГБ "
                            + "(свободно {3:F3} ГБ), ЦП {4:F1} %",
                            iteration,
                            elapsedSeconds,
                            usedMemory,
                            freeMemory,
                            cpuLoad);
                    }

                    WriteFinishInfo(
                        writer,
                        iteration,
                        lastSuccessfulIteration,
                        null);
                }
                catch (Exception exception)
                {
                    Environment.ExitCode = 1;
                    WriteFinishInfo(
                        writer,
                        iteration,
                        lastSuccessfulIteration,
                        exception);
                    Console.WriteLine(
                        "Остановка на итерации {0}: {1}",
                        iteration,
                        exception.Message);
                }
            }

            Console.WriteLine("Тестирование завершено.");
        }

        /// <summary>
        /// Создаёт счётчик общей загрузки процессора.
        /// </summary>
        /// <returns>Экземпляр счётчика.</returns>
        private static PerformanceCounter CreateCpuCounter()
        {
            var counter = new PerformanceCounter(
                "Processor",
                "% Processor Time",
                "_Total",
                true);
            counter.NextValue();
            return counter;
        }

        /// <summary>
        /// Строит модель и измеряет длительность операции.
        /// </summary>
        /// <param name="builder">Строитель модели.</param>
        /// <param name="parameters">Параметры модели.</param>
        /// <param name="stopwatch">Секундомер.</param>
        /// <returns>Длительность построения, с.</returns>
        private static double BuildAndMeasure(
            StoolBuilder builder,
            StoolParameters parameters,
            Stopwatch stopwatch)
        {
            stopwatch.Restart();
            builder.Build(parameters);
            stopwatch.Stop();
            return stopwatch.Elapsed.TotalMilliseconds
                / MillisecondsInSecond;
        }

        /// <summary>
        /// Определяет объём используемой физической памяти.
        /// </summary>
        /// <param name="computerInfo">Сведения о компьютере.</param>
        /// <returns>Занятая память всех процессов, ГБ.</returns>
        private static double GetUsedMemoryGb(
            ComputerInfo computerInfo)
        {
            double usedBytes = computerInfo.TotalPhysicalMemory
                - computerInfo.AvailablePhysicalMemory;
            return usedBytes / BytesInGigabyte;
        }

        /// <summary>
        /// Определяет объём свободной физической памяти.
        /// </summary>
        /// <param name="computerInfo">Сведения о компьютере.</param>
        /// <returns>Свободная память, ГБ.</returns>
        private static double GetFreeMemoryGb(
            ComputerInfo computerInfo)
        {
            return computerInfo.AvailablePhysicalMemory
                / BytesInGigabyte;
        }

        /// <summary>
        /// Считывает текущую загрузку процессора.
        /// </summary>
        /// <param name="counter">Счётчик загрузки процессора.</param>
        /// <returns>Загрузка процессора, %.</returns>
        private static double ReadCpuLoad(PerformanceCounter counter)
        {
            return counter.NextValue();
        }

        /// <summary>
        /// Записывает сведения о запуске тестирования.
        /// </summary>
        /// <param name="writer">Писатель журнала.</param>
        /// <param name="maxIterations">
        /// Максимальное число итераций; 0 — без ограничения.
        /// </param>
        /// <param name="keepOpen">Оставлять документы открытыми.</param>
        private static void WriteStartInfo(
            StreamWriter writer,
            int maxIterations,
            bool keepOpen)
        {
            var computerInfo = new ComputerInfo();
            string iterationLimit = maxIterations > 0
                ? maxIterations.ToString(
                    CultureInfo.InvariantCulture)
                : "без ограничения";

            writer.WriteLine(
                "# Нагрузочное тестирование плагина «Табуретка»");
            writer.WriteLine(
                "# Начало: {0:yyyy-MM-dd HH:mm:ss}",
                DateTime.Now);
            writer.WriteLine(
                "# Параметры: H = 450 мм, W = 400 мм, D = 400 мм, "
                + "d = 40 мм, t = 30 мм, ножки круглые, царги "
                + "отключены");
            writer.WriteLine(keepOpen
                ? "# Режим: документы остаются открытыми"
                : "# Режим: закрытие перед замером ОЗУ");
            writer.WriteLine(
                "# Лимит итераций: {0}",
                iterationLimit);
            string environmentFormat =
                "# ОС: {0} ({1}), процессорных потоков: {2}, "
                + "всего ОЗУ: {3:F2} ГБ";
            double totalMemoryGb =
                computerInfo.TotalPhysicalMemory / BytesInGigabyte;
            string environmentLine = string.Format(
                CultureInfo.InvariantCulture,
                environmentFormat,
                computerInfo.OSFullName,
                computerInfo.OSVersion,
                Environment.ProcessorCount,
                totalMemoryGb);
            writer.WriteLine(environmentLine);
            writer.WriteLine("# До 5 ч, резерв 3 ГБ. Н/Д при числе процессов КОМПАСа, отличном от одного.");
            writer.WriteLine(LogHeader);
            writer.Flush();
        }

        /// <summary>
        /// Записывает результаты одной итерации.
        /// </summary>
        /// <param name="writer">Писатель журнала.</param>
        /// <param name="iteration">Номер итерации.</param>
        /// <param name="elapsedSeconds">Время построения, с.</param>
        /// <param name="usedMemory">Занятая память, ГБ.</param>
        /// <param name="freeMemory">Свободная память, ГБ.</param>
        /// <param name="cpuLoad">Загрузка процессора, %.</param>
        private static void WriteIteration(
            StreamWriter writer,
            int iteration,
            double elapsedSeconds,
            double usedMemory,
            double freeMemory,
            double cpuLoad)
        {
            string line = string.Format(
                CultureInfo.InvariantCulture,
                "{0}\t{1}\t{2}\t{3}\t{4}",
                iteration,
                elapsedSeconds.ToString(
                    ElapsedFormat,
                    CultureInfo.InvariantCulture),
                usedMemory.ToString(
                    MemoryFormat,
                    CultureInfo.InvariantCulture),
                freeMemory.ToString(
                    MemoryFormat,
                    CultureInfo.InvariantCulture),
                cpuLoad.ToString(
                    CpuFormat,
                    CultureInfo.InvariantCulture));
            var processes = Process.GetProcessesByName("KOMPAS");
            string memory = "Н/Д";
            try
            {
                if (processes.Length == 1)
                {
                    double gb = processes[0].WorkingSet64 / BytesInGigabyte;
                    memory = gb.ToString(MemoryFormat, CultureInfo.InvariantCulture);
                }
            }
            catch (InvalidOperationException)
            {
                memory = "Н/Д";
            }
            finally
            {
                foreach (var process in processes)
                {
                    process.Dispose();
                }
            }

            writer.WriteLine(line + "\t" + memory);
            writer.Flush();
        }

        /// <summary>
        /// Записывает причину завершения цикла и сведения
        /// о последней успешной итерации.
        /// </summary>
        /// <param name="writer">Писатель журнала.</param>
        /// <param name="attemptedIteration">
        /// Номер итерации, на которой произошла ошибка.
        /// </param>
        /// <param name="lastSuccessfulIteration">
        /// Номер последней успешной итерации.
        /// </param>
        /// <param name="exception">
        /// Исключение, остановившее цикл; null при штатном
        /// завершении по лимиту итераций.
        /// </param>
        private static void WriteFinishInfo(
            StreamWriter writer,
            int attemptedIteration,
            int lastSuccessfulIteration,
            Exception exception)
        {
            if (exception == null)
            {
                string finishFormat =
                    "# Завершение: достигнут лимит итераций; "
                    + "последняя успешная итерация: {0}";
                string finishLine = string.Format(
                    CultureInfo.InvariantCulture,
                    finishFormat,
                    lastSuccessfulIteration);
                writer.WriteLine(finishLine);
            }
            else
            {
                string message = exception.Message
                    .Replace("\r", " ")
                    .Replace("\n", " ");
                string errorFormat =
                    "# Остановка: {0} на итерации {1}; "
                    + "последняя успешная итерация: {2}; "
                    + "сообщение: {3}";
                string errorType = exception.GetType().FullName;
                string errorLine = string.Format(
                    CultureInfo.InvariantCulture,
                    errorFormat,
                    errorType,
                    attemptedIteration,
                    lastSuccessfulIteration,
                    message);
                writer.WriteLine(errorLine);
            }

            writer.Flush();
        }
    }
}
