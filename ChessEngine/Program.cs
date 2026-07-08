using System.Text;
using ChessEngine.Entities;

Console.OutputEncoding = Encoding.UTF8;

var gameState = new State();

PrintBoard(gameState.Board);

static void PrintBoard(IReadOnlyList<List<Square>> board)
{
    const string separator = "  +---+---+---+---+---+---+---+---+";

    Console.WriteLine(separator);

    for (var rank = 8; rank >= 1; rank--)
    {
        Console.Write($"{rank} |");

        foreach (var square in board[rank - 1])
        {
            Console.Write($" {square.Display} |");
        }

        Console.WriteLine();
        Console.WriteLine(separator);
    }

    Console.WriteLine("    A   B   C   D   E   F   G   H");
}
