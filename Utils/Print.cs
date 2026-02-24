using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetroDevsAPI.Utils
{
    public class Print
    {
        public static void InfoPrint(string caption, string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"[*] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({DateTime.Now}) [{caption}] {message}");
        }

        public static void WarningPrint(string caption, string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("[!] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({DateTime.Now}) [{caption}] {message}");
        }

        public static void ErrorPrint(string caption, string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("[X] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({DateTime.Now}) [{caption}] {message}");
        }

        public static void SuccessPrint(string caption, string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("[v] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({DateTime.Now}) [{caption}] {message}");
        }
    }
}