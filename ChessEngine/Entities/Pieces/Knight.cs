using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class Knight : Piece
{
    public Knight(PieceColor color) : base(PieceType.Knight, color)
    {
    }

    public override int Value => 3;

    protected override char WhiteSymbol => '\u2658';

    protected override char BlackSymbol => '\u265E';
}
