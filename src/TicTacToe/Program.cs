using TicTacToe;

// Only this file touches the real console.
var output = Console.Out;

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true; // we exit ourselves, with code 0 (R16, R17)
    ConsoleGame.OnCancel(output, Environment.Exit);
};

return new ConsoleGame(Console.In, output).Run();
