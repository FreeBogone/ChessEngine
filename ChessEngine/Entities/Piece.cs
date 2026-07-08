using ChessEngine.Enums;

namespace ChessEngine.Entities;

public abstract class Piece
{
    public PieceType PieceType { get; }

    public PieceColor Color { get; }

    public abstract int Value { get; }

    public char Symbol => Color == PieceColor.White ? WhiteSymbol : BlackSymbol;

    protected abstract char WhiteSymbol { get; }

    protected abstract char BlackSymbol { get; }

    protected Piece(PieceType pieceType, PieceColor color)
    {
        PieceType = pieceType;
        Color = color;
    }

    public override string ToString()
    {
        return Symbol.ToString();
    }
}
