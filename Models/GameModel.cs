using Minesweeper.Models;

namespace Minesweeper.Models
{
    /// <summary>
    /// Manages the core game state and business logic for Minesweeper
    /// </summary>
    public class GameModel
    {
        private readonly Board _board;
        private GameState _currentState;

        /// <summary>
        /// The game board containing cells and mine information
        /// </summary>
        public Board Board => _board;

        /// <summary>
        /// Current state of the game (Playing, Won, Lost)
        /// </summary>
        public GameState CurrentState => _currentState;

        /// <summary>
        /// Creates a new GameModel with the specified board
        /// </summary>
        /// <param name="board">The game board to manage</param>
        public GameModel(Board board)
        {
            _board = board ?? throw new ArgumentNullException(nameof(board));
            _currentState = GameState.Playing;
        }

        /// <summary>
        /// Creates a new GameModel with the specified difficulty level
        /// </summary>
        /// <param name="difficulty">The difficulty configuration</param>
        public GameModel(DifficultyLevel difficulty)
        {
            _board = new Board(difficulty);
            _currentState = GameState.Playing;
        }

        /// <summary>
        /// Determines if the game has been won (all non-mine cells revealed)
        /// </summary>
        /// <returns>True if all non-mine cells are revealed, false otherwise</returns>
        public bool IsGameWon()
        {
            // If game is already lost, it cannot be won
            if (_currentState == GameState.Lost)
                return false;

            // Check if all non-mine cells are revealed
            for (int row = 0; row < _board.Rows; row++)
            {
                for (int col = 0; col < _board.Cols; col++)
                {
                    var cell = _board[row, col];
                    
                    // If we find a non-mine cell that is not revealed, game is not won
                    if (!cell.HasMine && !cell.IsRevealed)
                    {
                        return false;
                    }
                }
            }

            // All non-mine cells are revealed
            return true;
        }

        /// <summary>
        /// Determines if the game has been lost (a mine has been revealed)
        /// </summary>
        /// <returns>True if a mine has been revealed, false otherwise</returns>
        public bool IsGameLost()
        {
            // Check if any mine has been revealed
            for (int row = 0; row < _board.Rows; row++)
            {
                for (int col = 0; col < _board.Cols; col++)
                {
                    var cell = _board[row, col];
                    
                    // If we find a mine that is revealed, game is lost
                    if (cell.HasMine && cell.IsRevealed)
                    {
                        return true;
                    }
                }
            }

            // No revealed mines found
            return false;
        }

        /// <summary>
        /// Updates the game state based on current board conditions
        /// Should be called after any board-changing operation
        /// </summary>
        public void UpdateGameState()
        {
            // Don't change state if game is already complete
            if (_currentState != GameState.Playing)
                return;

            // Check for loss condition first (mine revealed)
            if (IsGameLost())
            {
                _currentState = GameState.Lost;
                RevealAllMines();
                return;
            }

            // Check for win condition (all non-mine cells revealed)
            if (IsGameWon())
            {
                _currentState = GameState.Won;
                AutoFlagRemainingMines();
                return;
            }

            // Game continues
            _currentState = GameState.Playing;
        }

        /// <summary>
        /// Reveals all mines on the board (called when game is lost)
        /// </summary>
        private void RevealAllMines()
        {
            for (int row = 0; row < _board.Rows; row++)
            {
                for (int col = 0; col < _board.Cols; col++)
                {
                    var cell = _board[row, col];
                    if (cell.HasMine)
                    {
                        cell.IsRevealed = true;
                    }
                }
            }
        }

        /// <summary>
        /// Automatically flags all remaining unflagged mines (called when game is won)
        /// </summary>
        private void AutoFlagRemainingMines()
        {
            for (int row = 0; row < _board.Rows; row++)
            {
                for (int col = 0; col < _board.Cols; col++)
                {
                    var cell = _board[row, col];
                    if (cell.HasMine && !cell.IsFlagged)
                    {
                        cell.IsFlagged = true;
                    }
                }
            }
        }

        /// <summary>
        /// Gets the remaining mine count (total mines minus flags placed)
        /// </summary>
        /// <returns>Number of mines remaining to be found</returns>
        public int GetRemainingMineCount()
        {
            return _board.GetRemainingMineCount();
        }

        /// <summary>
        /// Checks if a cell can be revealed (not already revealed, not flagged, game still playing)
        /// </summary>
        /// <param name="row">Row of the cell to check</param>
        /// <param name="col">Column of the cell to check</param>
        /// <returns>True if the cell can be revealed</returns>
        public bool CanRevealCell(int row, int col)
        {
            // Cannot perform actions if game is complete
            if (_currentState != GameState.Playing)
                return false;

            return _board.CanRevealCell(row, col);
        }

        /// <summary>
        /// Checks if a cell can be flagged (not already revealed, game still playing)
        /// </summary>
        /// <param name="row">Row of the cell to check</param>
        /// <param name="col">Column of the cell to check</param>
        /// <returns>True if the cell can be flagged</returns>
        public bool CanFlagCell(int row, int col)
        {
            // Cannot perform actions if game is complete
            if (_currentState != GameState.Playing)
                return false;

            // Validate coordinates
            if (!_board.IsValidCoordinate(row, col))
                return false;

            var cell = _board[row, col];
            
            // Cannot flag already revealed cells
            return !cell.IsRevealed;
        }

        /// <summary>
        /// Reveals a cell and updates game state accordingly
        /// </summary>
        /// <param name="row">Row of the cell to reveal</param>
        /// <param name="col">Column of the cell to reveal</param>
        /// <returns>True if cell was successfully revealed, false otherwise</returns>
        public bool RevealCell(int row, int col)
        {
            if (!CanRevealCell(row, col))
                return false;

            // Reveal the cell using board's flood-fill method
            bool revealed = _board.RevealCellWithFloodFill(row, col);
            
            if (revealed)
            {
                // Update game state after revealing
                UpdateGameState();
            }

            return revealed;
        }

        /// <summary>
        /// Toggles the flag state of a cell
        /// </summary>
        /// <param name="row">Row of the cell to toggle flag</param>
        /// <param name="col">Column of the cell to toggle flag</param>
        /// <returns>True if flag was successfully toggled, false otherwise</returns>
        public bool ToggleFlag(int row, int col)
        {
            if (!CanFlagCell(row, col))
                return false;

            return _board.ToggleFlag(row, col);
        }

        /// <summary>
        /// Resets the game to initial playing state with a new board of the same difficulty
        /// </summary>
        /// <param name="difficulty">The difficulty level for the new game</param>
        public void ResetGame(DifficultyLevel difficulty)
        {
            // Create new board with same dimensions
            var newBoard = new Board(difficulty);
            
            // Replace the current board (this will be handled by creating a new GameModel)
            // For now, we'll reset the current state
            _currentState = GameState.Playing;
            
            // Note: In a full implementation, this might require recreating the GameModel
            // or having a more sophisticated reset mechanism
        }
    }
}