using System;
using System.Collections.Generic;
using System.Text;

namespace hangman
{
    internal class Display
    {
        public void Clear()
        {
            Console.Clear();
        }

        public void SendMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void SendError(string message)
        {
            Console.WriteLine();
            Console.WriteLine($">> {message}");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
