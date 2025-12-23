using System;
using Minesweeper.Models;

namespace Minesweeper.Tests
{
    /// <summary>
    /// Simple test to verify GameModel functionality without property-based testing framework
    /// </summary>
    public class SimpleGameModelTest
    {
        public static void RunTests()
        {
            Console.WriteLine("Running GameModel tests...");
            
            TestWinCondition();
            TestLossCondition();
            TestGameCompletionPreventsActions();
            TestAutoFlagOnWin();
            TestRevealAllMinesOnLoss();
            
            Console.WriteLine("All GameModel tests passed!");
        }
        
        private static void TestWinCondition()
        {
            Console.WriteLine("Testing win condition...");
            
            // Create a small board for testing
            var board = new Board(3, 3);
            board.PlaceMines(1); // Place 1 mine
            board.CalculateAdjacentMineCounts();
            
            var gameModel = new GameModel(board);
            
            // Initially game should not be won
            Assert(gameModel.CurrentState == GameState.Playing, "Game should start in Playing state");
            Assert(!gameModel.IsGameWon(), "Game should not be won initially");
            
            // Reveal all non-mine cells
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    var cell = board[row, col];
                    if (!cell.HasMine)
                    {
                        cell.IsRevealed = true;
                    }
                }
            }
            
            // Now game should be won
            Assert(gameModel.IsGameWon(), "Game should be won when all non-mine cells are revealed");
            
            gameModel.UpdateGameState();
            Assert(gameModel.CurrentState == GameState.Won, "Game state should be Won");
            
            Console.WriteLine("Win condition test passed!");
        }
        
        private static void TestLossCondition()
        {
            Console.WriteLine("Testing loss condition...");
            
            var board = new Board(3, 3);
            board.PlaceMines(1);
            board.CalculateAdjacentMineCounts();
            
            var gameModel = new GameModel(board);
            
            // Find and reveal a mine
            bool foundMine = false;
            for (int row = 0; row < 3 && !foundMine; row++)
            {
                for (int col = 0; col < 3 && !foundMine; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        foundMine = true;
                        cell.IsRevealed = true;
                        
                        Assert(gameModel.IsGameLost(), "Game should be lost when mine is revealed");
                        
                        gameModel.UpdateGameState();
                        Assert(gameModel.CurrentState == GameState.Lost, "Game state should be Lost");
                    }
                }
            }
            
            Assert(foundMine, "Should have found at least one mine");
            Console.WriteLine("Loss condition test passed!");
        }
        
        private static void TestGameCompletionPreventsActions()
        {
            Console.WriteLine("Testing game completion prevents actions...");
            
            var board = new Board(3, 3);
            board.PlaceMines(1);
            board.CalculateAdjacentMineCounts();
            
            var gameModel = new GameModel(board);
            
            // Reveal all non-mine cells to win
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    var cell = board[row, col];
                    if (!cell.HasMine)
                    {
                        cell.IsRevealed = true;
                    }
                }
            }
            
            gameModel.UpdateGameState();
            Assert(gameModel.CurrentState == GameState.Won, "Game should be won");
            
            // Try to perform actions - should be prevented
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Assert(!gameModel.CanRevealCell(row, col), "Should not be able to reveal cells when game is complete");
                    Assert(!gameModel.CanFlagCell(row, col), "Should not be able to flag cells when game is complete");
                }
            }
            
            Console.WriteLine("Game completion prevents actions test passed!");
        }
        
        private static void TestAutoFlagOnWin()
        {
            Console.WriteLine("Testing auto-flag on win...");
            
            var board = new Board(3, 3);
            board.PlaceMines(2);
            board.CalculateAdjacentMineCounts();
            
            var gameModel = new GameModel(board);
            
            // Reveal all non-mine cells
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    var cell = board[row, col];
                    if (!cell.HasMine)
                    {
                        cell.IsRevealed = true;
                    }
                }
            }
            
            gameModel.UpdateGameState();
            Assert(gameModel.CurrentState == GameState.Won, "Game should be won");
            
            // All mines should now be flagged
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert(cell.IsFlagged, "All mines should be auto-flagged on win");
                    }
                }
            }
            
            Console.WriteLine("Auto-flag on win test passed!");
        }
        
        private static void TestRevealAllMinesOnLoss()
        {
            Console.WriteLine("Testing reveal all mines on loss...");
            
            var board = new Board(3, 3);
            board.PlaceMines(2);
            board.CalculateAdjacentMineCounts();
            
            var gameModel = new GameModel(board);
            
            // Find and reveal one mine
            bool foundMine = false;
            for (int row = 0; row < 3 && !foundMine; row++)
            {
                for (int col = 0; col < 3 && !foundMine; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        foundMine = true;
                        cell.IsRevealed = true;
                        gameModel.UpdateGameState();
                    }
                }
            }
            
            Assert(gameModel.CurrentState == GameState.Lost, "Game should be lost");
            
            // All mines should now be revealed
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert(cell.IsRevealed, "All mines should be revealed on loss");
                    }
                }
            }
            
            Console.WriteLine("Reveal all mines on loss test passed!");
        }
        
        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception($"Assertion failed: {message}");
            }
        }
    }
}
