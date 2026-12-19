using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF04.Methods
{
    internal static class Helpers
    {
        internal static void Error(string msg) 
        {
            Console.ForegroundColor = ConsoleColor.Red; 
            Console.WriteLine(msg);
            Console.ResetColor(); 
        }
        internal static void Ok(string msg) 
        { 
            Console.ForegroundColor = ConsoleColor.Green; 
            Console.WriteLine(msg); 
            Console.ResetColor(); 
        }
        internal static string ReadText(string label, Func<string, bool> valid, string errorMsg)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                var s = Console.ReadLine()?.Trim() ?? "";
                if (valid(s)) return s;
                Error(errorMsg);
            }
        }

        internal static int ReadInt(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                if (int.TryParse(Console.ReadLine(), out var n)) return n;
                Error("Please enter a valid number.");
            }
        }

        internal static DateTime ReadDate(string label)
        {
            while (true)
            {
                Console.Write($"{label} (yyyy-MM-dd): ");
                if (DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd",
                        null, System.Globalization.DateTimeStyles.None, out var d) && d < DateTime.Today)
                    return d;
                Error("Invalid date. Use yyyy-MM-dd and a date in the past.");
            }
        }
        internal static T ReadEnum<T>(string label) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();
            while (true)
            {
                Console.WriteLine($"{label}:");
                foreach (var v in values) Console.WriteLine($"    {Convert.ToInt32(v)}) {v}");
                Console.Write("  Choice: ");
                if (int.TryParse(Console.ReadLine(), out var n) && Enum.IsDefined(typeof(T), n))
                    return (T)(object)n;
                Error("Invalid choice.");
            }
        }

    }
}
