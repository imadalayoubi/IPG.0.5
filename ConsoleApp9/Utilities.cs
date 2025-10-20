using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public static class Utilities
    {
        public interface ILogger
        {
            void Info(string msg);
            void Warn(string msg);
            void Error(string msg);
        }

        public class ConsoleLogger : ILogger
        {
            public void Info(string msg) => Console.WriteLine($"[INFO] {msg}");
            public void Warn(string msg) => Console.WriteLine($"[WARN] {msg}");
            public void Error(string msg) => Console.WriteLine($"[ERROR] {msg}");
        }

        // default logger (can be swapped in tests)
        public static ILogger Logger { get; set; } = new ConsoleLogger();

        public static class IdGenerator
        {
            private static int _counter = 0;
            public static int NextId() => Interlocked.Increment(ref _counter);
        }

        // IUserInteractor to abstract Console IO
        public interface IUserInteractor
        {
            string ReadString(string prompt, bool allowEmpty = false);
            int ReadInt(string prompt, bool allowNegative = false);
            decimal ReadDecimal(string prompt, bool allowNegative = false);
            DateTime ReadDate(string prompt);
            string ReadOption(string prompt, string[] valid);
            void WriteLine(string line);
        }

        public class ConsoleInteractor : IUserInteractor
        {
            public string ReadString(string prompt, bool allowEmpty = false)
            {
                while (true)
                {
                    Console.Write($"{prompt}: ");
                    var s = Console.ReadLine();
                    if (allowEmpty || !string.IsNullOrWhiteSpace(s)) return s?.Trim();
                    Logger.Error("Input cannot be empty.");
                }
            }

            public int ReadInt(string prompt, bool allowNegative = false)
            {
                while (true)
                {
                    Console.Write($"{prompt}: ");
                    var s = Console.ReadLine();
                    if (int.TryParse(s, out int v) && (allowNegative || v >= 0)) return v;
                    Logger.Error("Invalid integer, try again.");
                }
            }

            public decimal ReadDecimal(string prompt, bool allowNegative = false)
            {
                while (true)
                {
                    Console.Write($"{prompt}: ");
                    var s = Console.ReadLine();
                    if (decimal.TryParse(s, out decimal v) && (allowNegative || v >= 0)) return v;
                    Logger.Error("Invalid decimal, try again.");
                }
            }

            public DateTime ReadDate(string prompt)
            {
                while (true)
                {
                    Console.Write($"{prompt} (yyyy-MM-dd): ");
                    var s = Console.ReadLine();
                    if (DateTime.TryParse(s, out DateTime d)) return d;
                    Logger.Error("Invalid date format.");
                }
            }

            public string ReadOption(string prompt, string[] valid)
            {
                while (true)
                {
                    Console.Write($"{prompt} ({string.Join("/", valid)}): ");
                    var s = Console.ReadLine()?.Trim().ToLower();
                    foreach (var v in valid) if (v.ToLower() == s) return s;
                    Logger.Error("Invalid option.");
                }
            }

            public void WriteLine(string line) => Console.WriteLine(line);
        }
    }
}
