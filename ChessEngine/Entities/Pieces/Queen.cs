using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class Queen : Piece
{
    public Queen(PieceColor color) : base(PieceType.Queen, color)
    {
    }

    public override int Value => 9;

    protected override char WhiteSymbol => '\u2655';

    protected override char BlackSymbol => '\u265B';
}
