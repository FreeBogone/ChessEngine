using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class Pawn : Piece
{
    public Pawn(PieceColor color) : base(PieceType.Pawn, color)
    {
    }

    public override int Value => 1;

    protected override char WhiteSymbol => '\u2659';

    protected override char BlackSymbol => '\u265F';
}
