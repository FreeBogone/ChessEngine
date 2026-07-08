using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class King : Piece
{
    public King(PieceColor color) : base(PieceType.King, color)
    {
    }

    public override int Value => 0;

    protected override char WhiteSymbol => '\u2654';

    protected override char BlackSymbol => '\u265A';
}
