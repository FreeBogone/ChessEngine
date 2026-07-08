using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class Bishop : Piece
{
    public Bishop(PieceColor color) : base(PieceType.Bishop, color)
    {
    }

    public override int Value => 3;

    protected override char WhiteSymbol => '\u2657';

    protected override char BlackSymbol => '\u265D';
}
