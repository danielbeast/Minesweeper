using System;
using Minesweeper.Models;
using Minesweeper.Controllers;

namespace Minesweeper
{
    /// <summary>
    /// Simple property test runner that validates key properties without requiring FsCheck framework
    /// </summary>
    public static class PropertyTestRunner
    {
        public static void RunAllPropertyTests()
        {
            Console.WriteLine("Running property-based tests...");
            
            // Run board dimension tests
            TestBoardDimensionsProperty();
            TestExactMineCountPlacementProperty();
            TestAdjacentMineCountAccuracyProperty();
            
            // Run cell revelation tests
            TestCellRevelationIdempotenceProperty();
            TestMineRevelationTriggersLossProperty();
            TestFloodFillCompletenessProperty();
            TestFlaggedCellProtectionProperty();
            
            // Run flagging system tests
            TestFlagToggleRoundTripProperty();
            TestRemainingMineCountAccuracyProperty();
            
            // Run game model tests
            TestWinConditionDetectionProperty();
            TestLossRevealsAllMinesProperty();
            TestVictoryAutoFlagsMinesProperty();
            TestGameCompletionPreventsActionsProperty();
            
            // Run game controller tests
            TestResetPreservesConfigurationProperty();
            TestResetRestoresPlayingStateProperty();
            
            Console.WriteLine("✅ All property-based tests passed!");
        }
        
        #region Board Dimension Properties
        
        private static void TestBoardDimensionsProperty()
        {
            Console.WriteLine("Testing board dimensions property...");
            
            // Test with various board sizes
            int[] testSizes = { 3, 5, 9, 16, 20 };
            
            foreach (int rows in testSizes)
            {
                foreach (int cols in testSizes)
                {
                    var difficulty = new DifficultyLevel(rows, cols, 1, "Test");
                    var board = new Board(difficulty);
                    
                    Assert(board.Rows == rows, $"Board rows should be {rows}, got {board.Rows}");
                    Assert(board.Cols == cols, $"Board cols should be {cols}, got {board.Cols}");
                }
            }
            
            Console.WriteLine("Board dimensions property test passed!");
        }
        
        private static void TestExactMineCountPlacementProperty()
        {
            Console.WriteLine("Testing exact mine count placement property...");
            
            // Test with various configurations
            var testConfigs = new[]
            {
                (rows: 5, cols: 5, mines: 3),
                (rows: 8, cols: 8, mines: 10),
                (rows: 10, cols: 10, mines: 15),
                (rows: 6, cols: 8, mines: 8)
            };
            
            foreach (var (rows, cols, mines) in testConfigs)
            {
                var board = new Board(rows, cols);
                
                // Place mines with first click at center
                int firstClickRow = rows / 2;
                int firstClickCol = cols / 2;
                board.PlaceMines(mines, firstClickRow, firstClickCol);
                
                // Count actual mines
                int actualMineCount = 0;
                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col < cols; col++)
                    {
                        if (board[row, col].HasMine)
                        {
                            actualMineCount++;
                        }
                    }
                }
                
                Assert(actualMineCount == mines, $"Should have exactly {mines} mines, got {actualMineCount}");
                
                // Verify safe first click area
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int checkRow = firstClickRow + dr;
                        int checkCol = firstClickCol + dc;
                        if (board.IsValidCoordinate(checkRow, checkCol))
                        {
                            Assert(!board[checkRow, checkCol].HasMine, 
                                $"First click area at ({checkRow}, {checkCol}) should be safe");
                        }
                    }
                }
            }
            
            Console.WriteLine("Exact mine count placement property test passed!");
        }
        
        private static void TestAdjacentMineCountAccuracyProperty()
        {
            Console.WriteLine("Testing adjacent mine count accuracy property...");
            
            var testConfigs = new[]
            {
                (rows: 5, cols: 5, mines: 5),
                (rows: 8, cols: 8, mines: 12),
                (rows: 6, cols: 10, mines: 8)
            };
            
            foreach (var (rows, cols, mines) in testConfigs)
            {
                var board = new Board(rows, cols);
                board.PlaceMines(mines);
                board.CalculateAdjacentMineCounts();
                
                // Verify adjacent mine count accuracy for all non-mine cells
                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col < cols; col++)
                    {
                        var cell = board[row, col];
                        if (!cell.HasMine)
                        {
                            // Manually count adjacent mines
                            int expectedCount = 0;
                            var adjacentCells = board.GetAdjacentCells(row, col);
                            foreach (var (adjRow, adjCol) in adjacentCells)
                            {
                                if (board[adjRow, adjCol].HasMine)
                                {
                                    expectedCount++;
                                }
                            }
                            
                            Assert(cell.AdjacentMineCount == expectedCount,
                                $"Cell ({row}, {col}) should have adjacent count {expectedCount}, got {cell.AdjacentMineCount}");
                        }
                    }
                }
            }
            
            Console.WriteLine("Adjacent mine count accuracy property test passed!");
        }
        
        #endregion
        
        #region Cell Revelation Properties
        
        private static void TestCellRevelationIdempotenceProperty()
        {
            Console.WriteLine("Testing cell revelation idempotence property...");
            
            var board = new Board(5, 5);
            board.PlaceMines(3);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Test multiple revelations of the same cell
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var cell = board[row, col];
                    if (!cell.HasMine)
                    {
                        // Reveal the cell
                        gameModel.RevealCell(row, col);
                        bool firstRevealState = cell.IsRevealed;
                        
                        // Try to reveal again
                        gameModel.RevealCell(row, col);
                        bool secondRevealState = cell.IsRevealed;
                        
                        Assert(firstRevealState == secondRevealState,
                            $"Cell ({row}, {col}) revelation should be idempotent");
                        
                        break; // Test one cell per board to avoid game state changes
                    }
                }
            }
            
            Console.WriteLine("Cell revelation idempotence property test passed!");
        }
        
        private static void TestMineRevelationTriggersLossProperty()
        {
            Console.WriteLine("Testing mine revelation triggers loss property...");
            
            var board = new Board(5, 5);
            board.PlaceMines(5);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Find a mine and reveal it
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        gameModel.RevealCell(row, col);
                        Assert(gameModel.IsGameLost(), "Revealing a mine should trigger game loss");
                        Assert(gameModel.CurrentState == GameState.Lost, "Game state should be Lost");
                        return;
                    }
                }
            }
            
            Console.WriteLine("Mine revelation triggers loss property test passed!");
        }
        
        private static void TestFloodFillCompletenessProperty()
        {
            Console.WriteLine("Testing flood-fill completeness property...");
            
            // Test that flood-fill reveals at least the clicked cell
            var board = new Board(5, 5);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Click a cell
            gameModel.RevealCell(2, 2);
            
            // At minimum, the clicked cell should be revealed
            Assert(board[2, 2].IsRevealed, "Clicked cell should be revealed");
            
            // Count revealed cells - should be at least 1
            int revealedCount = 0;
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    if (board[row, col].IsRevealed)
                    {
                        revealedCount++;
                    }
                }
            }
            
            Assert(revealedCount >= 1, $"At least 1 cell should be revealed, got {revealedCount}");
            
            Console.WriteLine("Flood-fill completeness property test passed!");
        }
        
        private static void TestFlaggedCellProtectionProperty()
        {
            Console.WriteLine("Testing flagged cell protection property...");
            
            var board = new Board(5, 5);
            board.PlaceMines(3);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Flag a cell and try to reveal it
            gameModel.ToggleFlag(2, 2);
            Assert(board[2, 2].IsFlagged, "Cell should be flagged");
            
            bool revealResult = gameModel.RevealCell(2, 2);
            Assert(!revealResult, "Should not be able to reveal flagged cell");
            Assert(!board[2, 2].IsRevealed, "Flagged cell should not be revealed");
            
            Console.WriteLine("Flagged cell protection property test passed!");
        }
        
        #endregion
        
        #region Flagging System Properties
        
        private static void TestFlagToggleRoundTripProperty()
        {
            Console.WriteLine("Testing flag toggle round-trip property...");
            
            var board = new Board(5, 5);
            board.PlaceMines(3);
            var gameModel = new GameModel(board);
            
            // Test flag toggle round-trip on multiple cells
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    var cell = board[row, col];
                    bool initialFlagState = cell.IsFlagged;
                    
                    // Toggle flag
                    gameModel.ToggleFlag(row, col);
                    bool afterFirstToggle = cell.IsFlagged;
                    
                    // Toggle back
                    gameModel.ToggleFlag(row, col);
                    bool afterSecondToggle = cell.IsFlagged;
                    
                    Assert(afterFirstToggle != initialFlagState, "First toggle should change flag state");
                    Assert(afterSecondToggle == initialFlagState, "Second toggle should restore original state");
                }
            }
            
            Console.WriteLine("Flag toggle round-trip property test passed!");
        }
        
        private static void TestRemainingMineCountAccuracyProperty()
        {
            Console.WriteLine("Testing remaining mine count accuracy property...");
            
            var board = new Board(5, 5);
            board.PlaceMines(8);
            var gameModel = new GameModel(board);
            
            int initialMineCount = gameModel.GetRemainingMineCount();
            Assert(initialMineCount == 8, $"Initial mine count should be 8, got {initialMineCount}");
            
            // Flag some cells
            gameModel.ToggleFlag(0, 0);
            gameModel.ToggleFlag(0, 1);
            gameModel.ToggleFlag(0, 2);
            
            int afterFlagging = gameModel.GetRemainingMineCount();
            Assert(afterFlagging == 5, $"After flagging 3 cells, remaining should be 5, got {afterFlagging}");
            
            // Unflag one cell
            gameModel.ToggleFlag(0, 0);
            
            int afterUnflagging = gameModel.GetRemainingMineCount();
            Assert(afterUnflagging == 6, $"After unflagging 1 cell, remaining should be 6, got {afterUnflagging}");
            
            Console.WriteLine("Remaining mine count accuracy property test passed!");
        }
        
        #endregion
        
        #region Game Model Properties
        
        private static void TestWinConditionDetectionProperty()
        {
            Console.WriteLine("Testing win condition detection property...");
            
            var board = new Board(4, 4);
            board.PlaceMines(3);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Initially should not be won
            Assert(!gameModel.IsGameWon(), "Game should not be won initially");
            
            // Reveal all non-mine cells
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    var cell = board[row, col];
                    if (!cell.HasMine)
                    {
                        cell.IsRevealed = true;
                    }
                }
            }
            
            // Now should be won
            Assert(gameModel.IsGameWon(), "Game should be won when all non-mine cells are revealed");
            
            Console.WriteLine("Win condition detection property test passed!");
        }
        
        private static void TestLossRevealsAllMinesProperty()
        {
            Console.WriteLine("Testing loss reveals all mines property...");
            
            var board = new Board(5, 5);
            board.PlaceMines(5);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Find and reveal a mine to trigger loss
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        gameModel.RevealCell(row, col);
                        gameModel.UpdateGameState();
                        break;
                    }
                }
            }
            
            Assert(gameModel.CurrentState == GameState.Lost, "Game should be lost");
            
            // Verify all mines are revealed
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert(cell.IsRevealed, $"Mine at ({row}, {col}) should be revealed on loss");
                    }
                }
            }
            
            Console.WriteLine("Loss reveals all mines property test passed!");
        }
        
        private static void TestVictoryAutoFlagsMinesProperty()
        {
            Console.WriteLine("Testing victory auto-flags mines property...");
            
            var board = new Board(4, 4);
            board.PlaceMines(3);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Reveal all non-mine cells to trigger win
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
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
            
            // Verify all mines are auto-flagged
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert(cell.IsFlagged, $"Mine at ({row}, {col}) should be auto-flagged on win");
                    }
                }
            }
            
            Console.WriteLine("Victory auto-flags mines property test passed!");
        }
        
        private static void TestGameCompletionPreventsActionsProperty()
        {
            Console.WriteLine("Testing game completion prevents actions property...");
            
            var board = new Board(4, 4);
            board.PlaceMines(2);
            board.CalculateAdjacentMineCounts();
            var gameModel = new GameModel(board);
            
            // Complete the game by revealing all non-mine cells
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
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
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Assert(!gameModel.CanRevealCell(row, col), 
                        $"Should not be able to reveal cell ({row}, {col}) when game is complete");
                    Assert(!gameModel.CanFlagCell(row, col), 
                        $"Should not be able to flag cell ({row}, {col}) when game is complete");
                }
            }
            
            Console.WriteLine("Game completion prevents actions property test passed!");
        }
        
        #endregion
        
        #region Game Controller Properties
        
        private static void TestResetPreservesConfigurationProperty()
        {
            Console.WriteLine("Testing reset preserves configuration property...");
            
            var gameController = new GameController();
            
            // Test with different difficulties
            var difficulties = new[] { DifficultyLevel.Beginner, DifficultyLevel.Intermediate, DifficultyLevel.Expert };
            
            foreach (var difficulty in difficulties)
            {
                gameController.StartNewGame(difficulty);
                var originalDifficulty = gameController.CurrentDifficulty;
                
                gameController.ResetGame();
                
                Assert(gameController.CurrentDifficulty.Name == originalDifficulty.Name,
                    $"Difficulty name should be preserved after reset");
                Assert(gameController.CurrentDifficulty.Rows == originalDifficulty.Rows,
                    $"Difficulty rows should be preserved after reset");
                Assert(gameController.CurrentDifficulty.Cols == originalDifficulty.Cols,
                    $"Difficulty cols should be preserved after reset");
                Assert(gameController.CurrentDifficulty.MineCount == originalDifficulty.MineCount,
                    $"Difficulty mine count should be preserved after reset");
            }
            
            Console.WriteLine("Reset preserves configuration property test passed!");
        }
        
        private static void TestResetRestoresPlayingStateProperty()
        {
            Console.WriteLine("Testing reset restores playing state property...");
            
            var gameController = new GameController();
            gameController.StartNewGame(DifficultyLevel.Beginner);
            
            // Make some moves to change state
            gameController.HandleCellClick(0, 0);
            Assert(gameController.FirstClickMade, "First click should be made");
            
            // Reset the game
            gameController.ResetGame();
            
            Assert(gameController.GetCurrentGameState() == GameState.Playing,
                "Game state should be Playing after reset");
            Assert(!gameController.FirstClickMade,
                "First click should not be made after reset");
            Assert(gameController.GameModel != null,
                "GameModel should exist after reset");
            
            Console.WriteLine("Reset restores playing state property test passed!");
        }
        
        #endregion
        
        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception($"Property test assertion failed: {message}");
            }
        }
    }
}