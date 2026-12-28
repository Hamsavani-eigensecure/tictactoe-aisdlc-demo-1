using TicTacToe;

namespace TicTacToe.Tests;

public class BoardRendererTests
{
    private static string Normalise(string text) => text.Replace("\r\n", "\n");

    [Fact]
    public void R20_EmptyBoard_ShowsNumbers1To9()
    {
        const string expected =
            " 1 | 2 | 3\n" +
            "---+---+---\n" +
            " 4 | 5 | 6\n" +
            "---+---+---\n" +
            " 7 | 8 | 9";

        Assert.Equal(expected, Normalise(BoardRenderer.Render(new Game())));
    }

    [Fact]
    public void R20_MixedBoard_MatchesSpecLayoutExactly()
    {
        var game = new Game();
        game.Play(5);
        game.Play(9);

        const string expected =
            " 1 | 2 | 3\n" +
            "---+---+---\n" +
            " 4 | X | 6\n" +
            "---+---+---\n" +
            " 7 | 8 | O";

        Assert.Equal(expected, Normalise(BoardRenderer.Render(game)));
    }

    [Fact]
    public void R1_SquareOne_IsTopLeft_SquareNine_IsBottomRight()
    {
        var game = new Game();
        game.Play(1);
        game.Play(9);

        var lines = Normalise(BoardRenderer.Render(game)).Split('\n');

        Assert.StartsWith(" X ", lines[0]);
        Assert.EndsWith(" O", lines[4]);
    }
}
