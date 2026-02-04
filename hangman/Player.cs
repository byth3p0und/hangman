using System;
using System.Collections.Generic;
using System.Text;

namespace hangman
{
    internal class Player
    {
        private const int MaxLives = 7;

        public int Lives { get; private set; }
        public bool IsAlive => Lives > 0;

        public Player()
        {
            Lives = MaxLives;
        }

        public void Damage()
        {
            Lives = Math.Max(0, Lives - 1);
        }
    }
}
