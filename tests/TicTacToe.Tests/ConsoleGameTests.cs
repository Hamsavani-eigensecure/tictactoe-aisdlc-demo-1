using TicTacToe;

namespace TicTacToe.Tests;

public class ConsoleGameTests
{
    private const string Title = "Tic Tac Toe\n";
    private const string PlayAgain = "Play again? (y/n): ";
    private const string Goodbye = "Goodbye!\n";
    private const string EnterNumber = "Please enter a number from 1 to 9, or q to quit.\n";
    private const string OutOfRange = "Out of range. Enter a number from 1 to 9.\n";
    private const string NotANumber = "Not a valid number. Enter a number from 1 to 9.\n";
    private const string EnterYOrN = "Please enter y or n.\n";
    private const string Divider = "---+---+---";

    private static readonly string[] XWinsTopRow = ["1", "4", "2", "5", "3"];

    private static string Prompt(char player) => $"Player {player}, choose a square (1-9, q to quit): ";

    /// <summary>Board text for 9 cells, e.g. "X2345678O", followed by a newline.</summary>
    private static string Board(string cells) =>
        $" {cells[0]} | {cells[1]} | {cells[2]}\n{Divider}\n" +
        $" {cells[3]} | {cells[4]} | {cells[5]}\n{Divider}\n" +
        $" {cells[6]} | {cells[7]} | {cells[8]}\n";

    private static readonly string EmptyBoard = Board("123456789");

    private static (int ExitCode, string Output) Run(params string[] lines)
    {
        var text = lines.Length == 0 ? "" : string.Join("\n", lines) + "\n";
        var output = new StringWriter();
        var exitCode = new ConsoleGame(new StringReader(text), output).Run();
        return (exitCode, Normalise(output.ToString()));
    }

    private static string Normalise(string text) => text.Replace("\r\n", "\n");

    private static int Count(string text, string part)
    {
        var count = 0;
        for (var i = text.IndexOf(part, StringComparison.Ordinal); i >= 0;
             i = text.IndexOf(part, i + part.Length, StringComparison.Ordinal))
        {
            count++;
        }

        return count;
    }

    private static int BoardCount(string output) => Count(output, Divider) / 2;

    // ---------- Input ----------

    [Fact]
    public void R8_SpacesAroundMove_AreIgnored()
    {
        var (_, output) = Run("  5  ", "q");

        Assert.Contains(Prompt('X') + Board("1234X6789"), output);
    }

    [Fact]
    public void R8_UpperCaseQ_AtMovePrompt_Quits()
    {
        var (exitCode, output) = Run(" Q ");

        Assert.Equal(0, exitCode);
        Assert.EndsWith(Prompt('X') + Goodbye, output);
    }

    [Theory]
    [InlineData("y", true)]
    [InlineData("Y", true)]
    [InlineData("  y ", true)]
    [InlineData("n", false)]
    [InlineData("N", false)]
    [InlineData(" N  ", false)]
    [InlineData("q", false)]
    [InlineData(" Q ", false)]
    public void R8_PlayAgainAnswers_IgnoreSpacesAndCase(string answer, bool startsNewGame)
    {
        var (exitCode, output) = Run([.. XWinsTopRow, answer, "q"]);

        Assert.Equal(0, exitCode);
        Assert.Equal(startsNewGame ? 7 : 6, BoardCount(output));
        Assert.Equal(1, Count(output, "Goodbye!"));
    }

    [Theory]
    [InlineData("1", "X23456789")]
    [InlineData("5", "1234X6789")]
    [InlineData("9", "12345678X")]
    public void R9_DigitChoosesThatSquare(string move, string expectedCells)
    {
        var (_, output) = Run(move, "q");

        Assert.Contains(Prompt('X') + Board(expectedCells) + Prompt('O'), output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void R10_Blank_ShowsEnterNumberMessage(string move)
    {
        var (_, output) = Run(move, "q");

        Assert.Equal(Title + EmptyBoard + Prompt('X') + EnterNumber + Prompt('X') + Goodbye, output);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("10")]
    [InlineData("-1")]
    [InlineData("-0")]
    [InlineData("05")]
    [InlineData("-5")]
    [InlineData("000000000000000000000000000001")]
    [InlineData("123456789012345678901234567890")]
    public void R10_DigitsNotOneToNine_ShowsOutOfRange(string move)
    {
        var (_, output) = Run(move, "q");

        Assert.Equal(Title + EmptyBoard + Prompt('X') + OutOfRange + Prompt('X') + Goodbye, output);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("1.5")]
    [InlineData("2,3")]
    [InlineData("+5")]
    [InlineData("-")]
    [InlineData("5 5")]
    [InlineData("q5")]
    [InlineData("quit")]
    [InlineData("٥")]   // Arabic-Indic five
    [InlineData("５")]  // full-width five
    public void R10_NotANumber_ShowsNotValidNumber(string move)
    {
        var (_, output) = Run(move, "q");

        Assert.Equal(Title + EmptyBoard + Prompt('X') + NotANumber + Prompt('X') + Goodbye, output);
    }

    [Fact]
    public void R10_TakenSquare_ShowsTakenMessage()
    {
        var (_, output) = Run("5", "5", "q");

        Assert.EndsWith(
            Prompt('O') + "Square 5 is already taken. Choose another.\n" + Prompt('O') + Goodbye,
            output);
    }

    [Fact]
    public void R10_InvalidInput_SamePlayerAskedAgain_BoardNotReprinted()
    {
        var (_, output) = Run("1", "abc", "", "0", "1", "2", "q");

        Assert.Equal(3, BoardCount(output)); // start, after 1, after 2
        Assert.Equal(5, Count(output, Prompt('O'))); // asked again after each of 4 bad inputs
        Assert.Contains(Prompt('O') + Board("XO3456789") + Prompt('X'), output);
    }

    [Fact]
    public void R11_NoLimitOnRetries()
    {
        var lines = Enumerable.Repeat("bad", 200).Append("5").Append("q").ToArray();

        var (_, output) = Run(lines);

        Assert.Equal(200, Count(output, NotANumber));
        Assert.Contains(Board("1234X6789"), output);
    }

    // ---------- After a game and quitting ----------

    [Fact]
    public void R12_Y_StartsNewGameWithEmptyBoard()
    {
        var (_, output) = Run([.. XWinsTopRow, "y", "q"]);

        Assert.EndsWith(PlayAgain + EmptyBoard + Prompt('X') + Goodbye, output);
    }

    [Fact]
    public void R12_N_Exits()
    {
        var (exitCode, output) = Run([.. XWinsTopRow, "n", "5"]);

        Assert.Equal(0, exitCode);
        Assert.EndsWith("Player X wins!\n" + PlayAgain + Goodbye, output);
    }

    [Fact]
    public void R12_PlayAgainIsAskedAfterADraw()
    {
        var (_, output) = Run("1", "2", "3", "5", "4", "6", "8", "7", "9", "n");

        Assert.EndsWith("It's a draw!\n" + PlayAgain + Goodbye, output);
    }

    [Fact]
    public void R2_SecondGame_XMovesFirst_EvenAfterOWins()
    {
        // O wins with 4-5-6.
        var (_, output) = Run("1", "4", "2", "5", "9", "6", "y", "q");

        Assert.Contains("Player O wins!\n", output);
        Assert.EndsWith(PlayAgain + EmptyBoard + Prompt('X') + Goodbye, output);
    }

    [Theory]
    [InlineData("maybe")]
    [InlineData("")]
    [InlineData("yes")]
    [InlineData("no")]
    [InlineData("1")]
    public void R13_OtherAnswer_AsksAgain(string answer)
    {
        var (_, output) = Run([.. XWinsTopRow, answer, "n"]);

        Assert.EndsWith(PlayAgain + EnterYOrN + PlayAgain + Goodbye, output);
    }

    [Fact]
    public void R14_Q_AtMovePrompt_ExitsAtOnce()
    {
        var (exitCode, output) = Run("5", "q", "1");

        Assert.Equal(0, exitCode);
        Assert.EndsWith(Prompt('O') + Goodbye, output);
        Assert.Equal(2, BoardCount(output));
    }

    [Fact]
    public void R14_Q_AtPlayAgainPrompt_ExitsAtOnce()
    {
        var (exitCode, output) = Run([.. XWinsTopRow, "q", "y"]);

        Assert.Equal(0, exitCode);
        Assert.EndsWith(PlayAgain + Goodbye, output);
    }

    [Fact]
    public void R15_EndOfInput_AtFirstPrompt_Exits()
    {
        var (exitCode, output) = Run();

        Assert.Equal(0, exitCode);
        Assert.Equal(Title + EmptyBoard + Prompt('X') + Goodbye, output);
    }

    [Fact]
    public void R15_EndOfInput_MidGame_Exits()
    {
        var (exitCode, output) = Run("5", "abc");

        Assert.Equal(0, exitCode);
        Assert.EndsWith(NotANumber + Prompt('O') + Goodbye, output);
    }

    [Fact]
    public void R15_EndOfInput_AtPlayAgainPrompt_Exits()
    {
        var (exitCode, output) = Run(XWinsTopRow);

        Assert.Equal(0, exitCode);
        Assert.EndsWith(PlayAgain + Goodbye, output);
    }

    [Fact]
    public void R16_OnCancel_PrintsGoodbye_AndExitsWithZero()
    {
        var output = new StringWriter();
        int? exitCode = null;

        ConsoleGame.OnCancel(output, code => exitCode = code);

        Assert.Equal(Goodbye, Normalise(output.ToString()));
        Assert.Equal(0, exitCode);
    }

    public static TheoryData<string[]> ExitPaths() =>
        new()
        {
            { [.. XWinsTopRow, "n"] },   // R12
            { ["5", "q"] },              // R14 at move prompt
            { [.. XWinsTopRow, "Q"] },   // R14 at play-again prompt
            { [] },                      // R15 at move prompt
            { [.. XWinsTopRow] },        // R15 at play-again prompt
        };

    [Theory]
    [MemberData(nameof(ExitPaths))]
    public void R17_EveryExit_PrintsGoodbyeOnce_AndReturnsZero(string[] lines)
    {
        var (exitCode, output) = Run(lines);

        Assert.Equal(0, exitCode);
        Assert.Equal(1, Count(output, "Goodbye!"));
        Assert.EndsWith(Goodbye, output);
    }

    [Fact]
    public void R17_CtrlCThenEndOfInput_PrintsGoodbyeOnce()
    {
        // On Windows, Ctrl+C can also make ReadLine return null, so both exit paths may run.
        var output = new StringWriter();
        var exitCodes = new List<int>();

        ConsoleGame.OnCancel(output, exitCodes.Add);
        var runExitCode = new ConsoleGame(new StringReader(""), output).Run();
        ConsoleGame.OnCancel(output, exitCodes.Add);

        Assert.Equal(1, Count(output.ToString(), "Goodbye!"));
        Assert.Equal(0, runExitCode);
        Assert.All(exitCodes, code => Assert.Equal(0, code));
    }

    // ---------- Console behaviour ----------

    [Fact]
    public void R18_Title_PrintedOnce_AtStart_AcrossTwoGames()
    {
        var (_, output) = Run([.. XWinsTopRow, "y", .. XWinsTopRow, "n"]);

        Assert.StartsWith(Title + EmptyBoard, output);
        Assert.Equal(1, Count(output, "Tic Tac Toe"));
        Assert.Equal(2, Count(output, "Player X wins!"));
    }

    [Fact]
    public void R19_BoardPrinted_AtStart_AndAfterEveryValidMove_IncludingLast()
    {
        var (_, output) = Run([.. XWinsTopRow, "n"]);

        Assert.Equal(6, BoardCount(output)); // start + 5 moves
        Assert.Contains(Prompt('X') + Board("XXXOO6789") + "Player X wins!\n", output);
    }

    [Fact]
    public void R21_Prompt_NamesCurrentPlayer()
    {
        var (_, output) = Run("5", "1", "q");

        Assert.Equal(
            Title + EmptyBoard +
            Prompt('X') + Board("1234X6789") +
            Prompt('O') + Board("O234X6789") +
            Prompt('X') + Goodbye,
            output);
    }

    [Theory]
    [InlineData(new[] { "1", "4", "2", "5", "3" }, "XXXOO6789", "Player X wins!")]
    [InlineData(new[] { "1", "4", "2", "5", "9", "6" }, "XX3OOO78X", "Player O wins!")]
    [InlineData(new[] { "1", "2", "3", "5", "4", "6", "8", "7", "9" }, "XOXXOOOXX", "It's a draw!")]
    public void R22_ResultPrintedAfterFinalBoard(string[] moves, string finalCells, string result)
    {
        var (_, output) = Run([.. moves, "n"]);

        Assert.EndsWith(Board(finalCells) + result + "\n" + PlayAgain + Goodbye, output);
    }

    [Fact]
    public void R22_SpecExampleEnding_MatchesExactly()
    {
        var (exitCode, output) = Run("1", "5", "2", "9", "5", "3", "n");

        var expected =
            Title + EmptyBoard +
            Prompt('X') + Board("X23456789") +
            Prompt('O') + Board("X234O6789") +
            Prompt('X') + Board("XX34O6789") +
            Prompt('O') + Board("XX34O678O") +
            Prompt('X') + "Square 5 is already taken. Choose another.\n" +
            Prompt('X') + Board("XXX4O678O") +
            "Player X wins!\n" +
            PlayAgain + Goodbye;

        Assert.Equal(0, exitCode);
        Assert.Equal(expected, output);
    }
}
