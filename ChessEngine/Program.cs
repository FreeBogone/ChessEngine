using System.Text;
using ChessEngine.Entities;
using ChessEngine.Enums;

Console.OutputEncoding = Encoding.UTF8;

var gameState = new State();

PrintWelcome();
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
            Console.BackgroundColor = square.SquareType == SquareType.Light
                ? ConsoleColor.Gray
                : ConsoleColor.DarkGray;

            Console.ForegroundColor = ConsoleColor.Black;

            Console.Write($" {square.Display} ");

            Console.ResetColor();
            Console.Write("|");
        }

        Console.WriteLine();
        Console.WriteLine(separator);
    }

    Console.WriteLine("    A   B   C   D   E   F   G   H");
}

static void PrintWelcome()
{
    Console.WriteLine("=======================================");

    Console.Write("=======");
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.Write(" WELCOME TO CHESS ENGINE ");
    Console.ResetColor();
    Console.WriteLine("=======");

    Console.WriteLine("=======================================");
}