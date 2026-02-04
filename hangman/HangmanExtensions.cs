using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace hangman
{
    internal static class HangmanExtensions
    {
        extension(ArgumentException) {
            internal static void ThrowIfNotAlphabetical(string input)
            {
                if (!input.All(char.IsLetter))
                {
                    throw new ArgumentException($"Input '{input}' is not purely alphabetical.", nameof(input));
                }
            }

            internal static void ThrowIfNotAlphabetical(char input)
            {
                if (!char.IsLetter(input))
                {
                    throw new ArgumentException($"Input '{input}' is not alphabetical.", nameof(input));
                }
            }
        }

        extension(InvalidOperationException)
        {
            internal static void ThrowIfGuessStateIsInvalid(GuessResult state)
            {
                if (state is GuessResult.InvalidState)
                {
                    throw new InvalidOperationException("Guess state is invalid.");
                }
            }
        }
    }
}
