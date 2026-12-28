using System.Runtime.CompilerServices;

namespace TicTacToe;

/// <summary>Prompts, input checks and the play-again loop. Works on any reader and writer.</summary>
public sealed class ConsoleGame(TextReader input, TextWriter output)
{
    // Remembers which writers have already said Goodbye!, so Ctrl+C and the normal exit
    // path never both print it (R17). Keyed per writer so tests stay independent.
    private static readonly ConditionalWeakTable<TextWriter, object> GoodbyeSaid = [];

    private enum Next { Continue, Quit }

    public int Run()
    {
        output.WriteLine("Tic Tac Toe");

        while (PlayOneGame() == Next.Continue && AskPlayAgain() == Next.Continue)
        {
        }

        SayGoodbye(output);
        return 0;
    }

    /// <summary>The Ctrl+C action (R16): says Goodbye! once, then exits with code 0.</summary>
    public static void OnCancel(TextWriter output, Action<int> exit)
    {
        SayGoodbye(output);
        exit(0);
    }

    private static void SayGoodbye(TextWriter output)
    {
        // The lock also makes a racing exit path wait until Goodbye! is written.
        lock (GoodbyeSaid)
        {
            if (GoodbyeSaid.TryAdd(output, new object()))
            {
                output.WriteLine("Goodbye!");
                output.Flush();
            }
        }
    }

    private Next PlayOneGame()
    {
        var game = new Game();
        output.WriteLine(BoardRenderer.Render(game));

        while (game.Status == GameStatus.InProgress)
        {
            output.Write($"Player {game.CurrentPlayer}, choose a square (1-9, q to quit): ");
            var line = input.ReadLine();
            if (line is null)
            {
                return Next.Quit;
            }

            var text = line.Trim();
            if (IsQ(text))
            {
                return Next.Quit;
            }

            var error = TryMove(game, text);
            if (error is not null)
            {
                output.WriteLine(error);
                continue;
            }

            output.WriteLine(BoardRenderer.Render(game));
        }

        output.WriteLine(game.Status == GameStatus.Draw ? "It's a draw!" : $"Player {game.Winner} wins!");
        return Next.Continue;
    }

    /// <summary>Plays the move, or returns the message explaining why it was not accepted.</summary>
    private static string? TryMove(Game game, string text)
    {
        if (text.Length == 0)
        {
            return "Please enter a number from 1 to 9, or q to quit.";
        }

        if (text.Length == 1 && text[0] is >= '1' and <= '9')
        {
            var square = text[0] - '0';
            return game.Play(square) == MoveResult.SquareTaken
                ? $"Square {square} is already taken. Choose another."
                : null;
        }

        return IsWholeNumber(text)
            ? "Out of range. Enter a number from 1 to 9."
            : "Not a valid number. Enter a number from 1 to 9.";
    }

    /// <summary>ASCII digits only, optionally after one leading '-'. Any length, so no overflow.</summary>
    private static bool IsWholeNumber(string text)
    {
        var digits = text.StartsWith('-') ? text[1..] : text;
        return digits.Length > 0 && digits.All(char.IsAsciiDigit);
    }

    private Next AskPlayAgain()
    {
        while (true)
        {
            output.Write("Play again? (y/n): ");
            var line = input.ReadLine();
            if (line is null)
            {
                return Next.Quit;
            }

            var text = line.Trim();
            if (text.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                return Next.Continue;
            }

            if (text.Equals("n", StringComparison.OrdinalIgnoreCase) || IsQ(text))
            {
                return Next.Quit;
            }

            output.WriteLine("Please enter y or n.");
        }
    }

    private static bool IsQ(string text) => text.Equals("q", StringComparison.OrdinalIgnoreCase);
}
