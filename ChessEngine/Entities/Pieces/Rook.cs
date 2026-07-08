using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class Rook : Piece
{
    public Rook(PieceColor color) : base(PieceType.Rook, color)
    {
    }

    public override int Value => 5;

    protected override char WhiteSymbol => '\u2656';

    protected override char BlackSymbol => '\u265C';
}
