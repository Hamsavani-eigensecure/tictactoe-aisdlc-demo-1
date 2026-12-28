namespace TicTacToe;

/// <summary>Turns a board into text.</summary>
public static class BoardRenderer
{
    private const string Divider = "---+---+---";

    public static string Render(Game game)
    {
        var rows = new[] { Row(game, 1), Divider, Row(game, 4), Divider, Row(game, 7) };
        return string.Join(Environment.NewLine, rows);
    }

    private static string Row(Game game, int first) =>
        $" {Cell(game, first)} | {Cell(game, first + 1)} | {Cell(game, first + 2)}";

    private static string Cell(Game game, int square) =>
        game.GetSquare(square)?.ToString() ?? square.ToString();
}
