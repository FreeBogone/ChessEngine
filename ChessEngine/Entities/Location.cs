using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ChessEngine.Entities;

public class Location
{
    public int Row { get; set; }

    public char Column { get; set; }

    public Location(int row, char column)
    {
        Row = row;
        Column = column;
    }
}