namespace TicTacToe;

public enum Player { X, O }

public enum GameStatus { InProgress, Won, Draw }

public enum MoveResult { Ok, SquareTaken, OutOfRange, GameOver }

/// <summary>Board, turns and win/draw rules. Knows nothing about input or output.</summary>
public sealed class Game
{
    private static readonly int[][] Lines =
    [
        [1, 2, 3], [4, 5, 6], [7, 8, 9],
        [1, 4, 7], [2, 5, 8], [3, 6, 9],
        [1, 5, 9], [3, 5, 7],
    ];

    // Index 0 is unused so squares can be addressed 1 to 9.
    private readonly Player?[] _squares = new Player?[10];
    private int _movesMade;

    public Player CurrentPlayer { get; private set; } = Player.X;

    public GameStatus Status { get; private set; } = GameStatus.InProgress;

    public Player? Winner { get; private set; }

    public Player? GetSquare(int square) =>
        IsOnBoard(square) ? _squares[square] : throw new ArgumentOutOfRangeException(nameof(square));

    public MoveResult Play(int square)
    {
        if (Status != GameStatus.InProgress)
        {
            return MoveResult.GameOver;
        }

        if (!IsOnBoard(square))
        {
            return MoveResult.OutOfRange;
        }

        if (_squares[square] is not null)
        {
            return MoveResult.SquareTaken;
        }

        _squares[square] = CurrentPlayer;
        _movesMade++;

        if (Lines.Any(line => line.All(s => _squares[s] == CurrentPlayer)))
        {
            Status = GameStatus.Won;
            Winner = CurrentPlayer;
        }
        else if (_movesMade == 9)
        {
            Status = GameStatus.Draw;
        }
        else
        {
            CurrentPlayer = CurrentPlayer == Player.X ? Player.O : Player.X;
        }

        return MoveResult.Ok;
    }

    private static bool IsOnBoard(int square) => square is >= 1 and <= 9;
}
