using NUnit.Framework;
using Minesweeper.Models;
using Minesweeper.Controllers;

namespace Minesweeper.Tests
{
    /// <summary>
    /// Simple unit tests for GameController functionality
    /// </summary>
    [TestFixture]
    public class SimpleGameControllerTest
    {
        [Test]
        public void GameController_StartNewGame_CreatesGameModel()
        {
            // Arrange
            var gameController = new GameController();
            var difficulty = DifficultyLevel.Beginner;

            // Act
            gameController.StartNewGame(difficulty);

            // Assert
            Assert.That(gameController.GameModel, Is.Not.Null);
            Assert.That(gameController.CurrentDifficulty.Rows, Is.EqualTo(difficulty.Rows));
            Assert.That(gameController.CurrentDifficulty.Cols, Is.EqualTo(difficulty.Cols));
            Assert.That(gameController.GetCurrentGameState(), Is.EqualTo(GameState.Playing));
        }

        [Test]
        public void GameController_ResetGame_RestoresPlayingState()
        {
            // Arrange
            var gameController = new GameController();
            var difficulty = DifficultyLevel.Beginner;
            gameController.StartNewGame(difficulty);
            
            var originalGameModel = gameController.GameModel;

            // Act
            gameController.ResetGame();

            // Assert
            Assert.That(gameController.GameModel, Is.Not.Null);
            Assert.That(gameController.GameModel, Is.Not.SameAs(originalGameModel));
            Assert.That(gameController.GetCurrentGameState(), Is.EqualTo(GameState.Playing));
            Assert.That(gameController.FirstClickMade, Is.False);
        }

        [Test]
        public void GameController_HandleCellClick_ProcessesClick()
        {
            // Arrange
            var gameController = new GameController();
            var difficulty = DifficultyLevel.Beginner;
            gameController.StartNewGame(difficulty);

            // Act
            bool result = gameController.HandleCellClick(0, 0);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(gameController.FirstClickMade, Is.True);
        }
    }
}
