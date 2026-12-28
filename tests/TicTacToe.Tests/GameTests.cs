using TicTacToe;

namespace TicTacToe.Tests;

public class GameTests
{
    private static readonly int[][] Lines =
    [
        [1, 2, 3], [4, 5, 6], [7, 8, 9],
        [1, 4, 7], [2, 5, 8], [3, 6, 9],
        [1, 5, 9], [3, 5, 7],
    ];

    private static Game PlayAll(params int[] squares)
    {
        var game = new Game();
        foreach (var square in squares)
        {
            Assert.Equal(MoveResult.Ok, game.Play(square));
        }

        return game;
    }

    private static bool IsLine(int[] squares) =>
        Lines.Any(line => line.All(squares.Contains));

    public static TheoryData<int, Player> AllLinesForBothPlayers()
    {
        var data = new TheoryData<int, Player>();
        for (var i = 0; i < Lines.Length; i++)
        {
            data.Add(i, Player.X);
            data.Add(i, Player.O);
        }

        return data;
    }

    [Fact]
    public void R1_NewGame_AllNineSquaresFree()
    {
        var game = new Game();

        for (var square = 1; square <= 9; square++)
        {
            Assert.Null(game.GetSquare(square));
        }

        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    public void R1_Play_FillsOnlyTheNumberedSquare(int square)
    {
        var game = PlayAll(square);

        for (var other = 1; other <= 9; other++)
        {
            Assert.Equal(other == square ? Player.X : null, game.GetSquare(other));
        }
    }

    [Fact]
    public void R2_NewGame_XMovesFirst()
    {
        Assert.Equal(Player.X, new Game().CurrentPlayer);
    }

    [Fact]
    public void R3_ValidMove_PassesTurnToOtherPlayer()
    {
        var game = new Game();

        game.Play(1);
        Assert.Equal(Player.O, game.CurrentPlayer);

        game.Play(2);
        Assert.Equal(Player.X, game.CurrentPlayer);
        Assert.Equal(Player.O, game.GetSquare(2));
    }

    [Theory]
    [MemberData(nameof(AllLinesForBothPlayers))]
    public void R4_CompletingAnyLine_Wins(int lineIndex, Player winner)
    {
        var line = Lines[lineIndex];
        var others = Enumerable.Range(1, 9).Except(line).ToArray();
        int[] moves;

        if (winner == Player.X)
        {
            moves = [line[0], others[0], line[1], others[1], line[2]];
        }
        else
        {
            var xMoves = Combinations(others, 3).First(c => !IsLine(c));
            moves = [xMoves[0], line[0], xMoves[1], line[1], xMoves[2], line[2]];
        }

        var game = new Game();
        for (var i = 0; i < moves.Length; i++)
        {
            Assert.Equal(GameStatus.InProgress, game.Status);
            Assert.Equal(MoveResult.Ok, game.Play(moves[i]));
        }

        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(winner, game.Winner);
    }

    [Fact]
    public void R5_FullBoardWithNoLine_IsDraw()
    {
        // X O X / X O O / O X X
        var game = PlayAll(1, 2, 3, 5, 4, 6, 8, 7, 9);

        Assert.Equal(GameStatus.Draw, game.Status);
        Assert.Null(game.Winner);
    }

    [Fact]
    public void R5_EightMovesWithNoLine_IsStillInProgress()
    {
        // Nobody can win any more, but the draw is not declared early.
        var game = PlayAll(1, 2, 3, 5, 4, 6, 8, 7);

        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Null(game.Winner);
    }

    [Fact]
    public void R6_WinOnNinthMove_IsNotADraw()
    {
        // X X O / O X X / O O X : X's 9th move on 9 completes the 1-5-9 diagonal.
        var game = PlayAll(1, 3, 2, 4, 5, 7, 6, 8);
        Assert.Equal(GameStatus.InProgress, game.Status);

        Assert.Equal(MoveResult.Ok, game.Play(9));

        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(Player.X, game.Winner);
    }

    [Fact]
    public void R7_AfterWin_MoveIsRejected_AndBoardUnchanged()
    {
        var game = PlayAll(1, 4, 2, 5, 3);

        Assert.Equal(MoveResult.GameOver, game.Play(9));
        Assert.Null(game.GetSquare(9));
        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(Player.X, game.Winner);
    }

    [Fact]
    public void R7_AfterDraw_MoveIsRejected()
    {
        var game = PlayAll(1, 2, 3, 5, 4, 6, 8, 7, 9);

        Assert.Equal(MoveResult.GameOver, game.Play(5));
        Assert.Equal(GameStatus.Draw, game.Status);
    }

    [Fact]
    public void R9_SquareOutsideOneToNine_IsRejected()
    {
        var game = new Game();

        Assert.Equal(MoveResult.OutOfRange, game.Play(0));
        Assert.Equal(MoveResult.OutOfRange, game.Play(10));
        Assert.Equal(Player.X, game.CurrentPlayer);
    }

    [Fact]
    public void R10_TakenSquare_IsRejected_AndTurnUnchanged()
    {
        var game = PlayAll(5);

        Assert.Equal(MoveResult.SquareTaken, game.Play(5));
        Assert.Equal(Player.O, game.CurrentPlayer);
        Assert.Equal(Player.X, game.GetSquare(5));
    }

    private static IEnumerable<int[]> Combinations(int[] items, int size)
    {
        if (size == 0)
        {
            yield return [];
            yield break;
        }

        for (var i = 0; i <= items.Length - size; i++)
        {
            foreach (var rest in Combinations(items[(i + 1)..], size - 1))
            {
                yield return [items[i], .. rest];
            }
        }
    }
}
