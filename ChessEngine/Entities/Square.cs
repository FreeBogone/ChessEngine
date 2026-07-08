using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class Square
{
    public SquareType SquareType { get; set; }

    public Piece CurrentPiece { get; set; } = null!;
}