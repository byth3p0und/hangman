using hangman;

var game = new Game(new Display(), new Controller());

while(!game.Initialized)
    game.Initialize();

game.Run();