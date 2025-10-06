using System;
using System.Collections.Generic;
using System.Linq;
using Checkers.Backend.Interfaces;
using Checkers.Backend.Models;
using Checkers.Backend.Services;

namespace Checkers.UI
{
    using System;

    namespace MyApp
    {
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Program started");
            }
        }
    }


    public class GameUI
    {
        private readonly IGameController _controller;
        private readonly IBoard _board;

        public GameUI(IGameController controller, IBoard board)
        {
            _controller = controller;
            _board = board;
        }

                public void PrintBoard(Position? selected = null, List<Position>? highlights = null)
        {
            highlights ??= new List<Position>();

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("    0   1   2   3   4   5   6   7");

            for (int y = 7; y >= 0; y--)
            {
                Console.Write($" {y} ");
                for (int x = 0; x < 8; x++)
                {
                    var square = _board.GetSquare(x, y);
                    var pos = new Position(x, y);
                    bool isSelected = selected != null && selected.X == x && selected.Y == y;
                    bool isHighlighted = highlights.Any(p => p.X == x && p.Y == y);

                    if (isSelected)
                        Console.BackgroundColor = ConsoleColor.DarkBlue;
                    else if (isHighlighted)
                        Console.BackgroundColor = ConsoleColor.DarkYellow;
                    else if ((x + y) % 2 == 0)
                        Console.BackgroundColor = ConsoleColor.Gray;
                    else
                        Console.BackgroundColor = ConsoleColor.DarkGray;

                    if (square.IsEmpty)
                    {
                        Console.Write("   ");
                    }
                    else
                    {
                        string symbol = square.Piece!.Type == PieceType.King
                            ? (square.Piece.Color == PieceColor.White ? "♔" : "♚")
                            : (square.Piece.Color == PieceColor.White ? "○" : "●");

                        Console.ForegroundColor = square.Piece.Color == PieceColor.White
                            ? ConsoleColor.White
                            : ConsoleColor.Red;

                        Console.Write($" {symbol} ");
                    }

                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }
        
        public void Run()
        {
            _controller.StartGame(); // print initial board
            PrintBoard();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"Current Player: {_controller.CurrentPlayer.Name} ({_controller.CurrentPlayer.Color})");

                // Get all valid pieces and their moves
                var movable = _controller.GetMovablePieces(_controller.CurrentPlayer.Color);

                if (movable.Count == 0)
                {
                    Console.WriteLine("No available moves. Game over!");
                    break;
                }

                // Show available pieces
                int index = 1;
                Console.WriteLine("Select a piece you want to move:");

                var movableList = movable.ToList();

                foreach (var kvp in movableList)
                {
                    Console.WriteLine($"{index}. ({kvp.Key.Position.X},{kvp.Key.Position.Y})");
                    index++;
                }

                Console.Write("Enter number (or 'exit'): ");
                string? input = Console.ReadLine();
                if (input?.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase) == true)
                {
                    Console.WriteLine("Exiting game...");
                    break;
                }

                if (!int.TryParse(input, out int choice) || choice <= 0 || choice > movableList.Count)
                {
                    Console.WriteLine("Invalid selection.");
                    continue;
                }

                // Selected piece
                var selectedPiece = movableList[choice - 1].Key;
                var validMoves = movableList[choice - 1].Value;

                Console.Clear();
                PrintBoard(selectedPiece.Position, validMoves.Select(m => new Position(m.x, m.y)).ToList());

                Console.WriteLine($"You selected piece at ({selectedPiece.Position.X},{selectedPiece.Position.Y})");
                Console.WriteLine("Select a position to move to:");

                for (int i = 0; i < validMoves.Count; i++)
                    Console.WriteLine($"{i + 1}. ({validMoves[i].x},{validMoves[i].y})");

                Console.Write("Enter number: ");
                string? moveInput = Console.ReadLine();

                if (!int.TryParse(moveInput, out int moveChoice) || moveChoice <= 0 || moveChoice > validMoves.Count)
                {
                    Console.WriteLine("Invalid move selection.");
                    continue;
                }

                var chosenMove = validMoves[moveChoice - 1];
                var move = new Move(
                    new Position(selectedPiece.Position.X, selectedPiece.Position.Y),
                    new Position(chosenMove.x, chosenMove.y)
                );

                if (_controller.ValidateMove(move))
                {
                    _controller.ApplyMove(move);

                    Console.Clear();
                    PrintBoard();
                    Console.WriteLine($"Moved from ({move.From.X},{move.From.Y}) → ({move.To.X},{move.To.Y})");
                }
                else
                {
                    Console.WriteLine("INVALID MOVE");
                }
            }

            Console.WriteLine("Thanks for playing!");
        }
        
    }
}
