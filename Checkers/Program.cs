using System;
using System.Collections.Generic;
using System.Linq;
using Checkers.Backend.Interfaces;
using Checkers.Backend.Models;
using Checkers.Backend.Services;

class Program
{
    static void Main(string[] args)
    {
        // Initialize board
        IBoard board = new Board();

        // Create players
        var players = new List<IPlayer>
        {
            new Player("Player1", PieceColor.Black),
            new Player("Player2", PieceColor.White)
        };

        // Initialize game controller
        var game = new GameController(board, players);

        // Subscribe to move event
        game.OnMoveApplied = (from, to) =>
        {
            Console.WriteLine($"Piece moved from {from.Position.X},{from.Position.Y} to {to.Position.X},{to.Position.Y}");
        };

        game.StartGame();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"Current Player: {game.CurrentPlayer.Name} ({game.CurrentPlayer.Color})");

            // Get all valid pieces and their moves
            var movable = game.GetMovablePieces(game.CurrentPlayer.Color);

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

            // Highlight the selected piece (blue) and valid moves (yellow)
            var highlightMoves = new List<Position>();

            foreach (var movedd in validMoves)
            {
                var pos = new Position(movedd.x, movedd.y);
                highlightMoves.Add(pos);
            }


            Console.WriteLine();
            Console.Clear();
            board.PrintBoard(selectedPiece.Position, highlightMoves);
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

            if (game.ValidateMove(move))
            {
                game.ApplyMove(move);

                // Print updated board
                Console.Clear();
                board.PrintBoard();
                Console.WriteLine($"Moved from ({move.From.X},{move.From.Y}) → ({move.To.X},{move.To.Y})");
            }
            else
            {
                Console.WriteLine("INVALID MOVE");
            }
        }
    }
}
