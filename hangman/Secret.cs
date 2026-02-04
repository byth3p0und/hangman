using System;
using System.Collections.Generic;
using System.Text;

namespace hangman
{
    internal class Secret
    {
        // todo: Make configurable
        private const char HIDDEN_SYMBOL = '_';

        private readonly string _value;
        private readonly List<char> _revealed = [];

        public string MaskedValue => string.Concat(_value.Select(x => _revealed.Contains(x)? x : HIDDEN_SYMBOL));
        public bool IsDiscovered => !_value.Distinct().Except(_revealed).Any();

        public Secret(string? value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            ArgumentException.ThrowIfNotAlphabetical(value);

            _value = value.ToUpperInvariant();
        }

        public GuessResult Guess(char letter)
        {
            if (IsDiscovered)
            {
                return GuessResult.InvalidState;
            }

            ArgumentException.ThrowIfNotAlphabetical(letter);
            letter = char.ToUpperInvariant(letter);

            if (_revealed.Contains(letter))
            {
                return GuessResult.AlreadyGuessed;
            }

            _revealed.Add(letter);

            return _value.Contains(letter)
                ? GuessResult.Correct
                : GuessResult.Incorrect;
        }
    }
}