using System;
using System.Collections.Generic;
using Checkers.Backend.Interfaces;
using Checkers.Backend.Models;
using Checkers.Backend.Services;
using Checkers.UI;

namespace Checkers
{
    class Program
    {
        static void Main(string[] args)
        {

            try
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
                IGameController gameController = new GameController(board, players);

                // Initialize UI
                GameUI gameUI = new GameUI(gameController, board);

                // Run the game loop inside GameUI
                gameUI.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.ReadKey();
            }
        }
    }
}
