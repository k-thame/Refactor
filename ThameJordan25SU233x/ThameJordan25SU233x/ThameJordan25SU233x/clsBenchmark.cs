using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace ThameJordan25SU233x
{
    // This class is used to time how long certain parts of the program take to run
    // It saves the results to a log file so I can see before and after performance
    internal static class clsBenchmark
    {
        // This is where the log file gets saved
        private static readonly string LogPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "SmolTech", "benchmark.log");

        private static readonly object _fileLock = new object();

        // Times how long an action takes and saves it to the log
        public static long Measure(string operationName, Action action)
        {
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            Log(operationName, sw.ElapsedMilliseconds);
            return sw.ElapsedMilliseconds;
        }

        // Same as above but works for methods that return a value
        public static T Measure<T>(string operationName, Func<T> func, out long elapsedMs)
        {
            var sw = Stopwatch.StartNew();
            T result = func();
            sw.Stop();
            elapsedMs = sw.ElapsedMilliseconds;
            Log(operationName, elapsedMs);
            return result;
        }

        // Writes one timing result to the log file
        public static void Log(string operationName, long elapsedMs)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath));
                string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {elapsedMs,6} ms | {operationName}";
                lock (_fileLock)
                    File.AppendAllText(LogPath, entry + Environment.NewLine, Encoding.UTF8);
            }
            catch { }
        }

        // Reads back everything in the log file as a list
        public static List<BenchmarkEntry> ReadLog()
        {
            var results = new List<BenchmarkEntry>();
            if (!File.Exists(LogPath)) return results;
            foreach (string line in File.ReadAllLines(LogPath, Encoding.UTF8))
            {
                string[] parts = line.Split('|');
                if (parts.Length < 3) continue;
                if (!long.TryParse(parts[1].Replace("ms", "").Trim(), out long ms)) continue;
                results.Add(new BenchmarkEntry
                {
                    Timestamp = parts[0].Trim(),
                    ElapsedMs = ms,
                    OperationName = parts[2].Trim()
                });
            }
            return results;
        }
    }

    internal class BenchmarkEntry
    {
        public string Timestamp { get; set; }
        public long ElapsedMs { get; set; }
        public string OperationName { get; set; }
    }
}