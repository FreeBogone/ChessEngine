using ChessEngine.Enums;

namespace ChessEngine.Entities;

public class Square
{
    public Location Location { get; set; } = null!;

    public SquareType SquareType { get; set; }

    public Piece? CurrentPiece { get; set; }

    public string Display => CurrentPiece?.ToString() ?? " ";

    public Square(Location location, SquareType squareType)
    {
        Location = location;
        SquareType = squareType;
    }
}
