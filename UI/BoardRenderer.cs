using System;
using System.Drawing;
using System.Windows.Forms;
using Minesweeper.Models;
using Minesweeper.Controllers;

namespace Minesweeper.UI
{
    /// <summary>
    /// Handles visual representation and rendering of the minesweeper game board
    /// </summary>
    public class BoardRenderer : IDisposable
    {
        private readonly Panel _gamePanel;
        private readonly GameModel _gameModel;
        private readonly GameController _gameController;
        private CellButton[,] _cellButtons = null!;
        private bool _disposed = false;

        // Visual constants
        private const int CELL_SIZE = 25;
        private const int CELL_MARGIN = 1;

        public BoardRenderer(Panel gamePanel, GameModel gameModel, GameController gameController)
        {
            _gamePanel = gamePanel ?? throw new ArgumentNullException(nameof(gamePanel));
            _gameModel = gameModel ?? throw new ArgumentNullException(nameof(gameModel));
            _gameController = gameController ?? throw new ArgumentNullException(nameof(gameController));

            InitializeBoard();
        }

        /// <summary>
        /// Initializes the board by creating and positioning all cell buttons
        /// </summary>
        private void InitializeBoard()
        {
            // Clear any existing controls
            ClearBoard();

            var board = _gameModel.Board;
            _cellButtons = new CellButton[board.Rows, board.Cols];

            // Calculate total board size
            int boardWidth = board.Cols * CELL_SIZE;
            int boardHeight = board.Rows * CELL_SIZE;

            // Set panel size to accommodate the board
            _gamePanel.AutoScrollMinSize = new Size(boardWidth, boardHeight);

            // Create cell buttons in a grid layout
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cell = board[row, col];
                    var cellButton = new CellButton(cell, row, col, _gameController);
                    
                    // Position the button
                    cellButton.Location = new Point(
                        col * CELL_SIZE + CELL_MARGIN,
                        row * CELL_SIZE + CELL_MARGIN
                    );

                    _cellButtons[row, col] = cellButton;
                    _gamePanel.Controls.Add(cellButton);
                }
            }

            // Center the board in the panel if there's extra space
            CenterBoard();
        }

        /// <summary>
        /// Centers the board within the game panel
        /// </summary>
        private void CenterBoard()
        {
            var board = _gameModel.Board;
            int boardWidth = board.Cols * CELL_SIZE;
            int boardHeight = board.Rows * CELL_SIZE;

            // Calculate centering offset
            int offsetX = Math.Max(0, (_gamePanel.ClientSize.Width - boardWidth) / 2);
            int offsetY = Math.Max(0, (_gamePanel.ClientSize.Height - boardHeight) / 2);

            // Apply offset to all cell buttons
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    var cellButton = _cellButtons[row, col];
                    cellButton.Location = new Point(
                        col * CELL_SIZE + offsetX,
                        row * CELL_SIZE + offsetY
                    );
                }
            }
        }

        /// <summary>
        /// Updates the appearance of all cells based on current game state
        /// </summary>
        public void UpdateAllCells()
        {
            var board = _gameModel.Board;
            
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    _cellButtons[row, col]?.UpdateAppearance();
                }
            }
        }

        /// <summary>
        /// Updates the appearance of a specific cell
        /// </summary>
        /// <param name="row">Row of the cell to update</param>
        /// <param name="col">Column of the cell to update</param>
        public void UpdateCell(int row, int col)
        {
            var board = _gameModel.Board;
            
            if (board.IsValidCoordinate(row, col))
            {
                _cellButtons[row, col]?.UpdateAppearance();
            }
        }

        /// <summary>
        /// Updates cells in a specific region (useful for flood-fill updates)
        /// </summary>
        /// <param name="startRow">Starting row of the region</param>
        /// <param name="startCol">Starting column of the region</param>
        /// <param name="endRow">Ending row of the region</param>
        /// <param name="endCol">Ending column of the region</param>
        public void UpdateRegion(int startRow, int startCol, int endRow, int endCol)
        {
            var board = _gameModel.Board;
            
            for (int row = Math.Max(0, startRow); row <= Math.Min(board.Rows - 1, endRow); row++)
            {
                for (int col = Math.Max(0, startCol); col <= Math.Min(board.Cols - 1, endCol); col++)
                {
                    _cellButtons[row, col]?.UpdateAppearance();
                }
            }
        }

        /// <summary>
        /// Handles dynamic board sizing for different difficulties
        /// </summary>
        /// <param name="difficulty">New difficulty level</param>
        public void ResizeForDifficulty(DifficultyLevel difficulty)
        {
            // This method would be called when difficulty changes
            // The MainForm handles recreation of the BoardRenderer, so this is mainly for reference
            
            int boardWidth = difficulty.Cols * CELL_SIZE;
            int boardHeight = difficulty.Rows * CELL_SIZE;
            
            _gamePanel.AutoScrollMinSize = new Size(boardWidth, boardHeight);
        }

        /// <summary>
        /// Gets the cell button at the specified coordinates
        /// </summary>
        /// <param name="row">Row coordinate</param>
        /// <param name="col">Column coordinate</param>
        /// <returns>CellButton at the specified position, or null if invalid coordinates</returns>
        public CellButton? GetCellButton(int row, int col)
        {
            var board = _gameModel.Board;
            
            if (board.IsValidCoordinate(row, col))
            {
                return _cellButtons[row, col];
            }
            
            return null;
        }

        /// <summary>
        /// Clears all existing cell buttons from the panel
        /// </summary>
        private void ClearBoard()
        {
            // Dispose of existing cell buttons
            if (_cellButtons != null)
            {
                for (int row = 0; row < _cellButtons.GetLength(0); row++)
                {
                    for (int col = 0; col < _cellButtons.GetLength(1); col++)
                    {
                        _cellButtons[row, col]?.Dispose();
                    }
                }
            }

            // Clear all controls from the panel
            _gamePanel.Controls.Clear();
        }

        /// <summary>
        /// Highlights cells for debugging or special effects (optional feature)
        /// </summary>
        /// <param name="row">Row to highlight</param>
        /// <param name="col">Column to highlight</param>
        /// <param name="color">Highlight color</param>
        public void HighlightCell(int row, int col, Color color)
        {
            var cellButton = GetCellButton(row, col);
            if (cellButton != null)
            {
                // Store original color and apply highlight
                // This could be enhanced with a timer to remove highlight after a delay
                cellButton.BackColor = color;
            }
        }

        /// <summary>
        /// Removes highlighting from all cells
        /// </summary>
        public void ClearHighlights()
        {
            // Update all cells to restore their normal appearance
            UpdateAllCells();
        }

        /// <summary>
        /// Gets the total size required for the current board
        /// </summary>
        /// <returns>Size required to display the entire board</returns>
        public Size GetBoardSize()
        {
            var board = _gameModel.Board;
            return new Size(
                board.Cols * CELL_SIZE,
                board.Rows * CELL_SIZE
            );
        }

        /// <summary>
        /// Enables or disables all cell buttons (useful for game over states)
        /// </summary>
        /// <param name="enabled">Whether buttons should be enabled</param>
        public void SetButtonsEnabled(bool enabled)
        {
            var board = _gameModel.Board;
            
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Cols; col++)
                {
                    if (_cellButtons[row, col] != null)
                    {
                        _cellButtons[row, col].Enabled = enabled;
                    }
                }
            }
        }

        /// <summary>
        /// Disposes of all resources used by the board renderer
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Protected dispose method
        /// </summary>
        /// <param name="disposing">Whether disposing from Dispose() method</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                ClearBoard();
                _disposed = true;
            }
        }

        /// <summary>
        /// Finalizer
        /// </summary>
        ~BoardRenderer()
        {
            Dispose(false);
        }
    }
}