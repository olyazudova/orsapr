namespace StressTesting
{
    using System;
    using System.Diagnostics;
    using System.IO;
    using Builder;
    using GlassParameters;
    using Microsoft.VisualBasic.Devices;

    /// <summary>
    /// Нагрузочное тестирование построителя бокала.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Коэффициент перевода байтов в гигабайты.
        /// </summary>
        private const double GigabyteInByte = 1.0 / 1073741824;

        /// <summary>
        /// Точка входа. Строит модель в бесконечном цикле и
        /// записывает в файл время построения, занятую память
        /// и загрузку процессора.
        /// </summary>
        private static void Main()
        {
            var connector = new KompasConnector();
            var builder = new GlassBuilder(connector);
            var parameters = new Parameters();
            var stopWatch = new Stopwatch();
            var count = 0;

            var cpuCounter = new PerformanceCounter(
                "Processor", "% Processor Time", "_Total");

            // Первое обращение к счетчику всегда возвращает 0.
            cpuCounter.NextValue();

            using (var streamWriter = new StreamWriter("log.txt"))
            {
                while (true)
                {
                    stopWatch.Start();
                    builder.Build(parameters);
                    stopWatch.Stop();

                    var cpuLoad = cpuCounter.NextValue();
                    var computerInfo = new ComputerInfo();
                    var usedMemory =
                        (computerInfo.TotalPhysicalMemory
                        - computerInfo.AvailablePhysicalMemory)
                        * GigabyteInByte;

                    streamWriter.WriteLine(
                        $"{++count}\t{stopWatch.ElapsedMilliseconds}"
                        + $"\t{usedMemory:F3}\t{cpuLoad:F1}");
                    streamWriter.Flush();
                    stopWatch.Reset();

                    // Закрываем модель, чтобы документы не копились.
                    connector.CloseDocument3D();
                }
            }
        }
    }
}