using System;
using Minesweeper.Models;
using Minesweeper.UI;

namespace Minesweeper.Controllers
{
    /// <summary>
    /// Central coordinator that manages game flow and user interactions
    /// </summary>
    public class GameController
    {
        private GameModel? _gameModel;
        private BoardRenderer? _boardRenderer;
        private MainForm? _mainForm;
        private DifficultyLevel _currentDifficulty;
        private bool _firstClickMade;

        /// <summary>
        /// Event fired when the game state changes
        /// </summary>
        public event EventHandler? GameStateChanged;

        /// <summary>
        /// Event fired when the mine count changes
        /// </summary>
        public event EventHandler? MineCountChanged;

        /// <summary>
        /// Event fired when the board needs to be updated
        /// </summary>
        public event EventHandler? BoardUpdated;

        /// <summary>
        /// Gets the current game model
        /// </summary>
        public GameModel? GameModel => _gameModel;

        /// <summary>
        /// Gets the current difficulty level
        /// </summary>
        public DifficultyLevel CurrentDifficulty => _currentDifficulty;

        /// <summary>
        /// Gets whether the first click has been made
        /// </summary>
        public bool FirstClickMade => _firstClickMade;

        /// <summary>
        /// Creates a new GameController
        /// </summary>
        public GameController()
        {
            _currentDifficulty = DifficultyLevel.Beginner;
            _firstClickMade = false;
        }

        /// <summary>
        /// Initializes the game controller with UI components
        /// </summary>
        /// <param name="mainForm">The main form</param>
        /// <param name="boardRenderer">The board renderer</param>
        public void Initialize(MainForm mainForm, BoardRenderer boardRenderer)
        {
            _mainForm = mainForm ?? throw new ArgumentNullException(nameof(mainForm));
            _boardRenderer = boardRenderer ?? throw new ArgumentNullException(nameof(boardRenderer));
        }

        /// <summary>
        /// Starts a new game with the specified difficulty
        /// </summary>
        /// <param name="difficulty">The difficulty level for the new game</param>
        public void StartNewGame(DifficultyLevel difficulty)
        {
            _currentDifficulty = difficulty;
            _firstClickMade = false;

            // Create new board without mines initially (for safe first click)
            var board = new Board(difficulty);
            _gameModel = new GameModel(board);

            // Notify UI components of the new game
            OnGameStateChanged();
            OnMineCountChanged();
            OnBoardUpdated();
        }

        /// <summary>
        /// Handles cell left-click events (revelation)
        /// </summary>
        /// <param name="row">Row of the clicked cell</param>
        /// <param name="col">Column of the clicked cell</param>
        /// <returns>True if the click was processed successfully</returns>
        public bool HandleCellClick(int row, int col)
        {
            if (_gameModel == null)
                return false;

            // Prevent actions if game is complete
            if (IsGameComplete())
                return false;

            // Handle first click - place mines avoiding the clicked cell
            if (!_firstClickMade)
            {
                PlaceMinesForFirstClick(row, col);
                _firstClickMade = true;
            }

            // Check if cell can be revealed
            if (!_gameModel.CanRevealCell(row, col))
                return false;

            // Reveal the cell
            bool revealed = _gameModel.RevealCell(row, col);

            if (revealed)
            {
                // Update UI in response to game state changes
                UpdateUIAfterAction();
            }

            return revealed;
        }

        /// <summary>
        /// Handles cell right-click events (flagging)
        /// </summary>
        /// <param name="row">Row of the clicked cell</param>
        /// <param name="col">Column of the clicked cell</param>
        /// <returns>True if the flag was toggled successfully</returns>
        public bool HandleCellRightClick(int row, int col)
        {
            if (_gameModel == null)
                return false;

            // Prevent actions if game is complete
            if (IsGameComplete())
                return false;

            // Check if cell can be flagged
            if (!_gameModel.CanFlagCell(row, col))
                return false;

            // Toggle the flag
            bool toggled = _gameModel.ToggleFlag(row, col);

            if (toggled)
            {
                // Update UI in response to flag change
                UpdateUIAfterAction();
            }

            return toggled;
        }

        /// <summary>
        /// Places mines on the board avoiding the first click position and its neighbors
        /// </summary>
        /// <param name="firstClickRow">Row of the first click</param>
        /// <param name="firstClickCol">Column of the first click</param>
        private void PlaceMinesForFirstClick(int firstClickRow, int firstClickCol)
        {
            if (_gameModel?.Board == null)
                return;

            // Place mines avoiding the first click area
            _gameModel.Board.PlaceMines(_currentDifficulty.MineCount, firstClickRow, firstClickCol);
            
            // Calculate adjacent mine counts
            _gameModel.Board.CalculateAdjacentMineCounts();
        }

        /// <summary>
        /// Gets the current game state
        /// </summary>
        /// <returns>Current game state</returns>
        public GameState GetCurrentGameState()
        {
            return _gameModel?.CurrentState ?? GameState.Playing;
        }

        /// <summary>
        /// Gets the remaining mine count
        /// </summary>
        /// <returns>Number of mines remaining to be found</returns>
        public int GetRemainingMineCount()
        {
            return _gameModel?.GetRemainingMineCount() ?? 0;
        }

        /// <summary>
        /// Checks if the game is complete (won or lost)
        /// </summary>
        /// <returns>True if the game is complete</returns>
        public bool IsGameComplete()
        {
            var state = GetCurrentGameState();
            return state == GameState.Won || state == GameState.Lost;
        }

        /// <summary>
        /// Resets the game to initial playing state with a new board of the same difficulty
        /// </summary>
        public void ResetGame()
        {
            ResetGame(_currentDifficulty);
        }

        /// <summary>
        /// Resets the game with the specified difficulty
        /// </summary>
        /// <param name="difficulty">The difficulty level for the new game</param>
        public void ResetGame(DifficultyLevel difficulty)
        {
            // Update current difficulty
            _currentDifficulty = difficulty;
            _firstClickMade = false;

            // Create new board without mines initially (for safe first click)
            var board = new Board(difficulty);
            _gameModel = new GameModel(board);

            // Update UI to reflect new board state
            UpdateUIAfterReset();
        }

        /// <summary>
        /// Updates UI components after a game reset
        /// </summary>
        private void UpdateUIAfterReset()
        {
            // Update board renderer if available
            _boardRenderer?.UpdateAllCells();

            // Update main form displays if available
            _mainForm?.UpdateGameStatus();
            _mainForm?.UpdateMineCount();

            // Fire events for any other subscribers
            OnGameStateChanged();
            OnMineCountChanged();
            OnBoardUpdated();
        }

        /// <summary>
        /// Updates UI components after a game action
        /// </summary>
        private void UpdateUIAfterAction()
        {
            // Update board renderer if available
            _boardRenderer?.UpdateAllCells();

            // Update main form displays if available
            _mainForm?.UpdateGameStatus();
            _mainForm?.UpdateMineCount();

            // Fire events for any other subscribers
            OnGameStateChanged();
            OnMineCountChanged();
            OnBoardUpdated();
        }

        /// <summary>
        /// Fires the GameStateChanged event
        /// </summary>
        protected virtual void OnGameStateChanged()
        {
            GameStateChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Fires the MineCountChanged event
        /// </summary>
        protected virtual void OnMineCountChanged()
        {
            MineCountChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Fires the BoardUpdated event
        /// </summary>
        protected virtual void OnBoardUpdated()
        {
            BoardUpdated?.Invoke(this, EventArgs.Empty);
        }
    }
}