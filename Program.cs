using System;
using System.Windows.Forms;
using Minesweeper.Models;
using Minesweeper.UI;

namespace Minesweeper
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Run integration tests first to ensure all components are properly wired
            try
            {
                RunIntegrationTests();
                Console.WriteLine("✅ All integration tests passed!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Integration test failed: {ex.Message}");
                return;
            }

            // Only run if not in test mode
            if (Environment.GetCommandLineArgs().Length == 1)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                // Create and run main form with all components properly wired
                Application.Run(new MainForm());
            }
        }

        private static void RunIntegrationTests()
        {
            Console.WriteLine("Running integration tests...");
            
            // Test component wiring and event flow
            TestComponentWiring();
            TestEventFlowAndStateSynchronization();
            TestCompleteGameWorkflows();
            
            // Run existing GameModel tests
            TestWinCondition();
            TestLossCondition();
            TestGameCompletionPreventsActions();
            TestAutoFlagOnWin();
            TestRevealAllMinesOnLoss();
            
            // Run property-based tests
            PropertyTestRunner.RunAllPropertyTests();
        }

        private static void TestComponentWiring()
        {
            Console.WriteLine("Testing component wiring...");
            
            // Test that all components can be created and wired together
            var gameController = new Controllers.GameController();
            var board = new Board(3, 3);
            var gameModel = new GameModel(board);
            
            // Verify components are properly initialized
            Assert(gameController != null, "GameController should be created");
            Assert(gameModel != null, "GameModel should be created");
            Assert(board != null, "Board should be created");
            
            // Test that GameController can start a new game
            gameController.StartNewGame(DifficultyLevel.Beginner);
            Assert(gameController.GameModel != null, "GameController should have a GameModel after starting new game");
            Assert(gameController.CurrentDifficulty.Name == "Beginner", "GameController should track current difficulty");
            
            Console.WriteLine("Component wiring test passed!");
        }

        private static void TestEventFlowAndStateSynchronization()
        {
            Console.WriteLine("Testing event flow and state synchronization...");
            
            var gameController = new Controllers.GameController();
            gameController.StartNewGame(DifficultyLevel.Beginner);
            
            // Test event firing
            bool gameStateEventFired = false;
            bool mineCountEventFired = false;
            bool boardUpdatedEventFired = false;
            
            gameController.GameStateChanged += (s, e) => gameStateEventFired = true;
            gameController.MineCountChanged += (s, e) => mineCountEventFired = true;
            gameController.BoardUpdated += (s, e) => boardUpdatedEventFired = true;
            
            // Trigger events by resetting game
            gameController.ResetGame();
            
            Assert(gameStateEventFired, "GameStateChanged event should fire");
            Assert(mineCountEventFired, "MineCountChanged event should fire");
            Assert(boardUpdatedEventFired, "BoardUpdated event should fire");
            
            // Test state synchronization
            var initialState = gameController.GetCurrentGameState();
            Assert(initialState == GameState.Playing, "Initial game state should be Playing");
            
            // Place mines first, then check mine count
            var gameModel = gameController.GameModel!;
            var board = gameModel.Board;
            board.PlaceMines(10);
            board.CalculateAdjacentMineCounts();
            
            var initialMineCount = gameController.GetRemainingMineCount();
            Assert(initialMineCount == 10, "Initial mine count should be 10 for beginner after placing mines");
            
            Console.WriteLine("Event flow and state synchronization test passed!");
        }

        private static void TestCompleteGameWorkflows()
        {
            Console.WriteLine("Testing complete game workflows...");
            
            // Test win workflow
            TestWinWorkflow();
            
            // Test loss workflow  
            TestLossWorkflow();
            
            // Test reset workflow
            TestResetWorkflow();
            
            Console.WriteLine("Complete game workflows test passed!");
        }

        private static void TestWinWorkflow()
        {
            Console.WriteLine("Testing win workflow...");
            
            var gameController = new Controllers.GameController();
            gameController.StartNewGame(DifficultyLevel.Beginner);
            
            // Simulate winning by revealing all non-mine cells
            var gameModel = gameController.GameModel!;
            var board = gameModel.Board;
            
            // Place mines first (simulate first click)
            board.PlaceMines(1, 0, 0); // Avoid top-left corner
            board.CalculateAdjacentMineCounts();
            
            // Reveal all non-mine cells
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (!cell.HasMine)
                    {
                        cell.IsRevealed = true;
                    }
                }
            }
            
            // Update game state
            gameModel.UpdateGameState();
            
            Assert(gameController.GetCurrentGameState() == GameState.Won, "Game should be won");
            Assert(gameController.IsGameComplete(), "Game should be complete");
            
            // Verify all mines are auto-flagged
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert(cell.IsFlagged, "All mines should be auto-flagged on win");
                    }
                }
            }
            
            Console.WriteLine("Win workflow test passed!");
        }

        private static void TestLossWorkflow()
        {
            Console.WriteLine("Testing loss workflow...");
            
            var gameController = new Controllers.GameController();
            gameController.StartNewGame(DifficultyLevel.Beginner);
            
            var gameModel = gameController.GameModel!;
            var board = gameModel.Board;
            
            // Place mines
            board.PlaceMines(1);
            board.CalculateAdjacentMineCounts();
            
            // Find and reveal a mine
            bool foundMine = false;
            for (int row = 0; row < board.Rows && !foundMine; row++)
            {
                for (int col = 0; col < board.Cols && !foundMine; col++)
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
            
            Assert(foundMine, "Should have found at least one mine");
            Assert(gameController.GetCurrentGameState() == GameState.Lost, "Game should be lost");
            Assert(gameController.IsGameComplete(), "Game should be complete");
            
            // Verify all mines are revealed
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert(cell.IsRevealed, "All mines should be revealed on loss");
                    }
                }
            }
            
            Console.WriteLine("Loss workflow test passed!");
        }

        private static void TestResetWorkflow()
        {
            Console.WriteLine("Testing reset workflow...");
            
            var gameController = new Controllers.GameController();
            gameController.StartNewGame(DifficultyLevel.Beginner);
            
            // Make some moves
            var originalGameModel = gameController.GameModel!;
            gameController.HandleCellClick(0, 0); // This will place mines and make first click
            
            // Reset the game
            gameController.ResetGame();
            
            // Verify reset worked
            Assert(gameController.GetCurrentGameState() == GameState.Playing, "Game state should be Playing after reset");
            Assert(!gameController.FirstClickMade, "First click should not be made after reset");
            Assert(gameController.GameModel != originalGameModel, "GameModel should be a new instance after reset");
            Assert(gameController.CurrentDifficulty.Name == "Beginner", "Difficulty should be preserved after reset");
            
            Console.WriteLine("Reset workflow test passed!");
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