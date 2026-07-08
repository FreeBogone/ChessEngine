using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class State
{
    public List<List<Square>> Board { get; } = new();

    public State()
    {
        for (var i = 1; i <= 8; i++)
        {
            var row = new List<Square>();

            for (var c = 'A'; c <= 'H'; c++)
            {
                var location = new Location(i, c);
                var type = GetSquareType(i, c);

                row.Add(new Square(location, type));
            }

            Board.Add(row);
        }

        AddStartingPieces(PieceColor.White, 1, 2);
        AddStartingPieces(PieceColor.Black, 8, 7);
    }

    private void AddStartingPieces(PieceColor color, int backRank, int pawnRank)
    {
        Board[pawnRank - 1].ForEach(square => square.CurrentPiece = new Pawn(color));

        Board[backRank - 1][0].CurrentPiece = new Rook(color);
        Board[backRank - 1][1].CurrentPiece = new Knight(color);
        Board[backRank - 1][2].CurrentPiece = new Bishop(color);
        Board[backRank - 1][3].CurrentPiece = new Queen(color);
        Board[backRank - 1][4].CurrentPiece = new King(color);
        Board[backRank - 1][5].CurrentPiece = new Bishop(color);
        Board[backRank - 1][6].CurrentPiece = new Knight(color);
        Board[backRank - 1][7].CurrentPiece = new Rook(color);
    }

    private static SquareType GetSquareType(int row, char column)
    {
        var columnNumber = column - 'A' + 1;

        return (row + columnNumber) % 2 == 0
            ? SquareType.Dark
            : SquareType.Light;
    }
}
