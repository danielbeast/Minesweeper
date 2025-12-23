using System;
using System.Linq;
using NUnit.Framework;
using Minesweeper.Models;
using Minesweeper.Controllers;
using Minesweeper.UI;
using System.Windows.Forms;

namespace Minesweeper.Tests
{
    /// <summary>
    /// Integration tests for complete game scenarios, user interaction sequences, and edge cases
    /// </summary>
    [TestFixture]
    public class IntegrationTests
    {
        private GameController _gameController;
        private Panel _testPanel;

        [SetUp]
        public void SetUp()
        {
            _gameController = new GameController();
            _testPanel = new Panel();
        }

        [TearDown]
        public void TearDown()
        {
            _testPanel?.Dispose();
        }

        #region Complete Game Scenarios

        [Test]
        public void CompleteWinScenario_RevealAllNonMineCells_GameWon()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Place mines to create predictable scenario
            board.PlaceMines(1, 0, 0); // Avoid top-left corner
            board.CalculateAdjacentMineCounts();

            // Act - Reveal all non-mine cells
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (!cell.HasMine && !cell.IsRevealed)
                    {
                        _gameController.HandleCellClick(row, col);
                    }
                }
            }

            // Assert
            Assert.That(_gameController.GetCurrentGameState(), Is.EqualTo(GameState.Won));
            Assert.That(_gameController.IsGameComplete(), Is.True);

            // Verify all mines are auto-flagged
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert.That(cell.IsFlagged, Is.True, $"Mine at ({row}, {col}) should be auto-flagged");
                    }
                }
            }
        }

        [Test]
        public void CompleteLossScenario_RevealMine_GameLost()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Place mines
            board.PlaceMines(5);
            board.CalculateAdjacentMineCounts();

            // Act - Find and reveal a mine
            bool mineRevealed = false;
            for (int row = 0; row < board.Rows && !mineRevealed; row++)
            {
                for (int col = 0; col < board.Cols && !mineRevealed; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        _gameController.HandleCellClick(row, col);
                        mineRevealed = true;
                    }
                }
            }

            // Assert
            Assert.That(mineRevealed, Is.True, "Should have found and revealed a mine");
            Assert.That(_gameController.GetCurrentGameState(), Is.EqualTo(GameState.Lost));
            Assert.That(_gameController.IsGameComplete(), Is.True);

            // Verify all mines are revealed
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        Assert.That(cell.IsRevealed, Is.True, $"Mine at ({row}, {col}) should be revealed");
                    }
                }
            }
        }

        [Test]
        public void CompleteResetScenario_ResetAfterGameComplete_NewGameStarted()
        {
            // Arrange - Start and complete a game
            _gameController.StartNewGame(DifficultyLevel.Intermediate);
            var originalGameModel = _gameController.GameModel!;
            var board = originalGameModel.Board;

            // Complete the game by revealing a mine
            board.PlaceMines(1);
            board.CalculateAdjacentMineCounts();
            
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        _gameController.HandleCellClick(row, col);
                        break;
                    }
                }
            }

            Assert.That(_gameController.GetCurrentGameState(), Is.EqualTo(GameState.Lost));

            // Act - Reset the game
            _gameController.ResetGame();

            // Assert
            Assert.That(_gameController.GameModel, Is.Not.SameAs(originalGameModel));
            Assert.That(_gameController.GetCurrentGameState(), Is.EqualTo(GameState.Playing));
            Assert.That(_gameController.FirstClickMade, Is.False);
            Assert.That(_gameController.CurrentDifficulty.Name, Is.EqualTo("Intermediate"));
        }

        #endregion

        #region User Interaction Sequences

        [Test]
        public void UserInteractionSequence_ClickFlagClick_ProperStateTransitions()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Place mines to avoid first click
            board.PlaceMines(1, 1, 1); // Avoid position (1,1)
            board.CalculateAdjacentMineCounts();

            var testCell = board[1, 1];
            Assert.That(testCell.HasMine, Is.False, "Test cell should not have a mine");

            // Act & Assert - Sequence of interactions
            
            // 1. Initial state
            Assert.That(testCell.IsRevealed, Is.False);
            Assert.That(testCell.IsFlagged, Is.False);

            // 2. Right-click to flag
            bool flagResult = _gameController.HandleCellRightClick(1, 1);
            Assert.That(flagResult, Is.True);
            Assert.That(testCell.IsFlagged, Is.True);

            // 3. Try to left-click flagged cell (should fail)
            bool clickResult = _gameController.HandleCellClick(1, 1);
            Assert.That(clickResult, Is.False);
            Assert.That(testCell.IsRevealed, Is.False);

            // 4. Right-click to unflag
            bool unflagResult = _gameController.HandleCellRightClick(1, 1);
            Assert.That(unflagResult, Is.True);
            Assert.That(testCell.IsFlagged, Is.False);

            // 5. Left-click to reveal
            bool revealResult = _gameController.HandleCellClick(1, 1);
            Assert.That(revealResult, Is.True);
            Assert.That(testCell.IsRevealed, Is.True);

            // 6. Try to flag revealed cell (should fail)
            bool flagRevealedResult = _gameController.HandleCellRightClick(1, 1);
            Assert.That(flagRevealedResult, Is.False);
        }

        [Test]
        public void UserInteractionSequence_FloodFillReveal_ConnectedEmptyCellsRevealed()
        {
            // Arrange - Create a board with a large empty area
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Place mines only in corners to create large empty area in center
            board[0, 0].HasMine = true;
            board[0, 8].HasMine = true;
            board[8, 0].HasMine = true;
            board[8, 8].HasMine = true;
            board.CalculateAdjacentMineCounts();

            // Act - Click in the center of the empty area
            bool result = _gameController.HandleCellClick(4, 4);

            // Assert
            Assert.That(result, Is.True);

            // Verify that a large connected area was revealed
            int revealedCount = 0;
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    if (board[row, col].IsRevealed)
                    {
                        revealedCount++;
                    }
                }
            }

            // Should have revealed many cells due to flood-fill
            Assert.That(revealedCount, Is.GreaterThan(20), "Flood-fill should reveal many connected empty cells");
        }

        [Test]
        public void UserInteractionSequence_DifficultyChange_NewGameWithCorrectSettings()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var beginnerModel = _gameController.GameModel!;

            // Act - Change to Expert difficulty
            _gameController.ResetGame(DifficultyLevel.Expert);

            // Assert
            Assert.That(_gameController.GameModel, Is.Not.SameAs(beginnerModel));
            Assert.That(_gameController.CurrentDifficulty.Name, Is.EqualTo("Expert"));
            Assert.That(_gameController.GameModel!.Board.Rows, Is.EqualTo(16));
            Assert.That(_gameController.GameModel!.Board.Cols, Is.EqualTo(30));
            Assert.That(_gameController.GetCurrentGameState(), Is.EqualTo(GameState.Playing));
        }

        #endregion

        #region Edge Cases and Boundary Conditions

        [Test]
        public void EdgeCase_ClickOutOfBounds_NoEffect()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Act - Try to click outside board boundaries
            bool result1 = _gameController.HandleCellClick(-1, 0);
            bool result2 = _gameController.HandleCellClick(0, -1);
            bool result3 = _gameController.HandleCellClick(board.Rows, 0);
            bool result4 = _gameController.HandleCellClick(0, board.Cols);

            // Assert
            Assert.That(result1, Is.False);
            Assert.That(result2, Is.False);
            Assert.That(result3, Is.False);
            Assert.That(result4, Is.False);
            Assert.That(_gameController.GetCurrentGameState(), Is.EqualTo(GameState.Playing));
        }

        [Test]
        public void EdgeCase_FirstClickOnMine_MineMovedToSafeLocation()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Pre-place a mine at position (0,0)
            board[0, 0].HasMine = true;
            board.CalculateAdjacentMineCounts();

            // Act - First click on the mine position
            bool result = _gameController.HandleCellClick(0, 0);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(_gameController.FirstClickMade, Is.True);
            Assert.That(_gameController.GetCurrentGameState(), Is.Not.EqualTo(GameState.Lost), 
                "First click should never result in game loss");

            // The mine should have been moved away from the first click area
            bool mineInSafeArea = false;
            for (int row = 0; row <= 1; row++)
            {
                for (int col = 0; col <= 1; col++)
                {
                    if (board[row, col].HasMine)
                    {
                        mineInSafeArea = true;
                        break;
                    }
                }
            }
            Assert.That(mineInSafeArea, Is.False, "No mines should be in the first click safe area");
        }

        [Test]
        public void EdgeCase_AllCellsFlagged_RemainingMineCountCorrect()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            board.PlaceMines(10);
            board.CalculateAdjacentMineCounts();

            int initialMineCount = _gameController.GetRemainingMineCount();

            // Act - Flag all cells
            int flaggedCount = 0;
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    if (_gameController.HandleCellRightClick(row, col))
                    {
                        flaggedCount++;
                    }
                }
            }

            // Assert
            Assert.That(flaggedCount, Is.EqualTo(board.Rows * board.Cols));
            Assert.That(_gameController.GetRemainingMineCount(), Is.EqualTo(initialMineCount - flaggedCount));
        }

        [Test]
        public void EdgeCase_GameCompletePreventsFurtherActions()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Complete the game by revealing a mine
            board.PlaceMines(1);
            board.CalculateAdjacentMineCounts();

            // Find and reveal a mine to end the game
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    if (cell.HasMine)
                    {
                        _gameController.HandleCellClick(row, col);
                        break;
                    }
                }
            }

            Assert.That(_gameController.IsGameComplete(), Is.True);

            // Act - Try to perform actions on completed game
            bool clickResult = _gameController.HandleCellClick(0, 0);
            bool flagResult = _gameController.HandleCellRightClick(0, 0);

            // Assert
            Assert.That(clickResult, Is.False, "Should not be able to click cells when game is complete");
            Assert.That(flagResult, Is.False, "Should not be able to flag cells when game is complete");
        }

        [Test]
        public void EdgeCase_SingleCellBoard_GamePlayable()
        {
            // Arrange - Create a custom 1x1 board
            var board = new Board(1, 1);
            var gameModel = new GameModel(board);
            var gameController = new GameController();

            // Manually set up the controller with the custom game model
            gameController.StartNewGame(DifficultyLevel.Beginner);

            // Act - Place no mines and reveal the single cell
            board.PlaceMines(0);
            board.CalculateAdjacentMineCounts();

            bool result = gameController.HandleCellClick(0, 0);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(board[0, 0].IsRevealed, Is.True);
        }

        [Test]
        public void EdgeCase_MaximumMines_GameStillPlayable()
        {
            // Arrange - Create a small board with maximum possible mines (leaving space for safe first click)
            _gameController.StartNewGame(DifficultyLevel.Beginner); // 9x9 = 81 cells
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            // Place maximum mines (81 - 9 safe cells around first click = 72 mines)
            int maxMines = (board.Rows * board.Cols) - 9; // Reserve 9 cells for safe first click
            board.PlaceMines(maxMines, 4, 4); // First click at center
            board.CalculateAdjacentMineCounts();

            // Act - Make first click
            bool result = _gameController.HandleCellClick(4, 4);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(_gameController.GetCurrentGameState(), Is.Not.EqualTo(GameState.Lost));
            
            // Verify safe area around first click
            for (int row = 3; row <= 5; row++)
            {
                for (int col = 3; col <= 5; col++)
                {
                    Assert.That(board[row, col].HasMine, Is.False, 
                        $"Cell ({row}, {col}) should be safe from first click");
                }
            }
        }

        #endregion

        #region Event Flow and State Synchronization Tests

        [Test]
        public void EventFlow_GameStateChanges_EventsFiredCorrectly()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            
            bool gameStateEventFired = false;
            bool mineCountEventFired = false;
            bool boardUpdatedEventFired = false;

            _gameController.GameStateChanged += (s, e) => gameStateEventFired = true;
            _gameController.MineCountChanged += (s, e) => mineCountEventFired = true;
            _gameController.BoardUpdated += (s, e) => boardUpdatedEventFired = true;

            // Act - Trigger events by resetting game
            _gameController.ResetGame();

            // Assert
            Assert.That(gameStateEventFired, Is.True, "GameStateChanged event should fire");
            Assert.That(mineCountEventFired, Is.True, "MineCountChanged event should fire");
            Assert.That(boardUpdatedEventFired, Is.True, "BoardUpdated event should fire");
        }

        [Test]
        public void StateSynchronization_MineCountAccuracy_AlwaysCorrect()
        {
            // Arrange
            _gameController.StartNewGame(DifficultyLevel.Beginner);
            var gameModel = _gameController.GameModel!;
            var board = gameModel.Board;

            board.PlaceMines(10);
            board.CalculateAdjacentMineCounts();

            // Act & Assert - Test mine count accuracy through various operations
            Assert.That(_gameController.GetRemainingMineCount(), Is.EqualTo(10));

            // Flag some cells
            _gameController.HandleCellRightClick(0, 0);
            _gameController.HandleCellRightClick(0, 1);
            Assert.That(_gameController.GetRemainingMineCount(), Is.EqualTo(8));

            // Unflag one cell
            _gameController.HandleCellRightClick(0, 0);
            Assert.That(_gameController.GetRemainingMineCount(), Is.EqualTo(9));

            // Flag more cells than there are mines
            for (int i = 0; i < 15; i++)
            {
                _gameController.HandleCellRightClick(i / 9, i % 9);
            }

            // Mine count can go negative (this is typical minesweeper behavior)
            Assert.That(_gameController.GetRemainingMineCount(), Is.LessThan(10));
        }

        #endregion
    }
}
