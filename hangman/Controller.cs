using System;
using System.Collections.Generic;
using System.Text;

namespace hangman
{
    internal class Controller
    {
        public string? GetWord(string caption)
        {
            Console.Write($"{caption}: ");
            return Console.ReadLine();
        }

        public char GetLetter(string caption)
        {
            Console.Write($"{caption}: ");
            return Console.ReadLine()!.Single();
        }
    }
}
