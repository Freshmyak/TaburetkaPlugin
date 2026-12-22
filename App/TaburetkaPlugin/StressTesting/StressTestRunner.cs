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
        /// Формат записи используемой памяти, ГБ.
        /// </summary>
        private const string MemoryFormat = "F4";

        /// <summary>
        /// Формат записи загрузки процессора, %.
        /// </summary>
        private const string CpuFormat = "F1";

        /// <summary>
        /// Минимальный остаток свободной физической памяти, ГБ.
        /// При меньшем значении цикл останавливается.
        /// </summary>
        private const double MinFreeMemoryGb = 3.0;

        /// <summary>
        /// Запускает цикл построения моделей.
        /// </summary>
        /// <param name="maxIterations">
        /// Максимальное число итераций; 0 — без ограничения.
        /// </param>
        /// <param name="logPath">Путь к файлу журнала.</param>
        public void Run(int maxIterations, string logPath)
        {
            var builder = new StoolBuilder();
            var parameters = new StoolParameters();
            var stopwatch = new Stopwatch();
            var computerInfo = new ComputerInfo();
            var cpuCounter = CreateCpuCounter();
            bool stoppedByMemory = false;

            using (var writer = new StreamWriter(
                logPath,
                false,
                Encoding.UTF8))
            {
                int iteration = 0;
                while (maxIterations <= 0
                    || iteration < maxIterations)
                {
                    WriteHeaderOnce(writer, iteration);
                    iteration++;
                    double elapsedSeconds = BuildAndMeasure(
                        builder,
                        parameters,
                        stopwatch);
                    double usedMemory = GetUsedMemoryGb(
                        computerInfo);
                    double cpuLoad = ReadCpuLoad(cpuCounter);
                    WriteIteration(
                        writer,
                        iteration,
                        elapsedSeconds,
                        usedMemory,
                        cpuLoad);
                    Console.WriteLine(
                        "Итерация {0}: {1:F3} с, {2:F3} ГБ, "
                        + "{3:F1} %",
                        iteration,
                        elapsedSeconds,
                        usedMemory,
                        cpuLoad);
                    builder.CloseDocument();

                    if (GetFreeMemoryGb(computerInfo)
                        < MinFreeMemoryGb)
                    {
                        stoppedByMemory = true;
                        break;
                    }
                }
            }

            WriteStopReason(stoppedByMemory);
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
        /// Выводит причину досрочной остановки цикла.
        /// </summary>
        /// <param name="stoppedByMemory">
        /// Признак остановки из-за нехватки памяти.
        /// </param>
        private static void WriteStopReason(bool stoppedByMemory)
        {
            if (stoppedByMemory)
            {
                Console.WriteLine(
                    "Остановка: свободной физической памяти "
                    + "осталось менее {0:F1} ГБ.",
                    MinFreeMemoryGb);
            }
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
        /// Записывает строку заголовка при первом запуске.
        /// </summary>
        /// <param name="writer">Писатель журнала.</param>
        /// <param name="iteration">Номер текущей итерации.</param>
        private static void WriteHeaderOnce(
            StreamWriter writer,
            int iteration)
        {
            if (iteration == 0)
            {
                writer.WriteLine(
                    "#\tВремя, с\tОЗУ, ГБ\tЦП, %");
                writer.Flush();
            }
        }

        /// <summary>
        /// Записывает результаты одной итерации.
        /// </summary>
        /// <param name="writer">Писатель журнала.</param>
        /// <param name="iteration">Номер итерации.</param>
        /// <param name="elapsedSeconds">Время построения, с.</param>
        /// <param name="usedMemory">Занятая память, ГБ.</param>
        /// <param name="cpuLoad">Загрузка процессора, %.</param>
        private static void WriteIteration(
            StreamWriter writer,
            int iteration,
            double elapsedSeconds,
            double usedMemory,
            double cpuLoad)
        {
            string line = string.Format(
                CultureInfo.InvariantCulture,
                "{0}\t{1}\t{2}\t{3}",
                iteration,
                elapsedSeconds.ToString(
                    ElapsedFormat,
                    CultureInfo.InvariantCulture),
                usedMemory.ToString(
                    MemoryFormat,
                    CultureInfo.InvariantCulture),
                cpuLoad.ToString(
                    CpuFormat,
                    CultureInfo.InvariantCulture));
            writer.WriteLine(line);
            writer.Flush();
        }
    }
}
