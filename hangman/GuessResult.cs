using System;
using System.Collections.Generic;
using System.Text;

namespace hangman
{
    internal enum GuessResult
    {
        InvalidState = -2,
        Unknown = -1,

        Correct = 0,
        Incorrect = 1,
        AlreadyGuessed = 2
    }
}
