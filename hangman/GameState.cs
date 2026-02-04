using System;
using System.Collections.Generic;
using System.Text;

namespace hangman
{
    internal enum GameState
    {
        Unknown = -1,

        Uninitialized = 0,

        SecretLoaded = 1,
        PlayerCreated = 2,
        InProgress = 3,
        GameOver = 4,
        Victory = 5
    }
}
