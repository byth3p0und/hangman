using System;
using System.Collections.Generic;
using System.Text;

namespace hangman
{
    internal class Game
    {
        private readonly Display _display;
        private readonly Controller _controller;

        private GameState _state = GameState.Uninitialized;
        private Secret? _secret;
        private Player? _player;

        public bool Initialized => _state >= GameState.PlayerCreated;

        public Game(Display display, Controller controller)
        {
            _display = display;
            _controller = controller;
        }

        public void Initialize()
        {
            _display.SendMessage("Welcome to Hangman!");

            try
            {
                var input = _controller.GetWord("Enter secret word");
                _secret = new Secret(input);
            }
            catch (ArgumentException e)
            {
                _display.SendError($"Invalid word captured: {e.Message}");
                _state = GameState.Uninitialized;
                return;
            }

            _state = GameState.SecretLoaded;

            _player = new Player();

            _state = GameState.PlayerCreated;
        }

        public void Run()
        {
            if (!Initialized)
            {
                throw new InvalidOperationException("Invalid game state.");
            }

            _state = GameState.InProgress;

            while (_state == GameState.InProgress)
            {
                _display.Clear();
                _display.SendMessage($"Lives remaining: {_player!.Lives}");
                _display.SendMessage($"Secret: {_secret!.MaskedValue}");
                var guessInput = char.ToUpperInvariant(_controller.GetLetter("Enter your guess"));
                var result = _secret.Guess(guessInput);

                InvalidOperationException.ThrowIfGuessStateIsInvalid(result);

                switch (result)
                {
                    case GuessResult.Correct:
                        if (_secret.IsDiscovered)
                        {
                            _state = GameState.Victory;
                        }

                        break;
                    case GuessResult.Incorrect:
                        _player.Damage();
                        if (!_player.IsAlive)
                        {
                            _state = GameState.GameOver;
                        }

                        break;
                    case GuessResult.AlreadyGuessed:
                        _display.SendError("You have already guessed that letter.");
                        break;
                }
            }

            _display.Clear();

            switch (_state)
            {
                case GameState.Victory:
                    _display.SendMessage($"Congratulations! You've discovered the secret word: {_secret!.MaskedValue}");
                    break;
                case GameState.GameOver:
                    _display.SendMessage("Game over! You've run out of lives.");
                    break;
            }
        }
    }
}
