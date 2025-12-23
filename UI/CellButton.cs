using System;
using System.Drawing;
using System.Windows.Forms;
using Minesweeper.Models;
using Minesweeper.Controllers;

namespace Minesweeper.UI
{
    /// <summary>
    /// Custom button control representing a single minesweeper cell
    /// </summary>
    public class CellButton : Button
    {
        private readonly Cell _cell;
        private readonly int _row;
        private readonly int _col;
        private readonly GameController _gameController;

        // Visual constants
        private const int CELL_SIZE = 25;
        private static readonly Font NumberFont = new Font("Arial", 10, FontStyle.Bold);
        private static readonly Font MineFont = new Font("Arial", 12, FontStyle.Bold);
        private static readonly Font FlagFont = new Font("Arial", 10, FontStyle.Bold);

        // Colors for different mine counts
        private static readonly Color[] NumberColors = {
            Color.Blue,      // 1
            Color.Green,     // 2
            Color.Red,       // 3
            Color.Purple,    // 4
            Color.Maroon,    // 5
            Color.Turquoise, // 6
            Color.Black,     // 7
            Color.Gray       // 8
        };

        public CellButton(Cell cell, int row, int col, GameController gameController)
        {
            _cell = cell ?? throw new ArgumentNullException(nameof(cell));
            _row = row;
            _col = col;
            _gameController = gameController ?? throw new ArgumentNullException(nameof(gameController));

            InitializeButton();
            UpdateAppearance();
        }

        /// <summary>
        /// Initializes the button properties and event handlers
        /// </summary>
        private void InitializeButton()
        {
            // Set button size and position
            this.Size = new Size(CELL_SIZE, CELL_SIZE);
            this.Location = new Point(_col * CELL_SIZE, _row * CELL_SIZE);
            
            // Set button style
            this.FlatStyle = FlatStyle.Standard;
            this.UseVisualStyleBackColor = true;
            this.Font = NumberFont;
            
            // Disable tab stop for cleaner navigation
            this.TabStop = false;
            
            // Add event handlers
            this.MouseDown += OnMouseDown;
            this.MouseUp += OnMouseUp;
        }

        /// <summary>
        /// Handles mouse down events for both left and right clicks
        /// </summary>
        private void OnMouseDown(object? sender, MouseEventArgs e)
        {
            // Prevent actions if game is complete
            if (_gameController.IsGameComplete())
                return;

            if (e.Button == MouseButtons.Left)
            {
                // Left click - reveal cell
                HandleLeftClick();
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Right click - toggle flag
                HandleRightClick();
            }
        }

        /// <summary>
        /// Handles mouse up events (currently unused but available for future enhancements)
        /// </summary>
        private void OnMouseUp(object? sender, MouseEventArgs e)
        {
            // Could be used for visual feedback on mouse release
        }

        /// <summary>
        /// Handles left-click events (cell revelation)
        /// </summary>
        private void HandleLeftClick()
        {
            // Use GameController to handle the click
            _gameController.HandleCellClick(_row, _col);
        }

        /// <summary>
        /// Handles right-click events (flag toggling)
        /// </summary>
        private void HandleRightClick()
        {
            // Use GameController to handle the right-click
            _gameController.HandleCellRightClick(_row, _col);
        }

        /// <summary>
        /// Updates the visual appearance of this cell based on its current state
        /// </summary>
        public void UpdateAppearance()
        {
            if (_cell.IsRevealed)
            {
                UpdateRevealedAppearance();
            }
            else if (_cell.IsFlagged)
            {
                UpdateFlaggedAppearance();
            }
            else
            {
                UpdateUnrevealedAppearance();
            }
        }

        /// <summary>
        /// Updates appearance for revealed cells
        /// </summary>
        private void UpdateRevealedAppearance()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.BackColor = Color.LightGray;
            this.ForeColor = Color.Black;
            
            if (_cell.HasMine)
            {
                // Show mine
                this.Text = "💣";
                this.Font = MineFont;
                this.BackColor = Color.Red;
                this.ForeColor = Color.Black;
            }
            else if (_cell.AdjacentMineCount > 0)
            {
                // Show number
                this.Text = _cell.AdjacentMineCount.ToString();
                this.Font = NumberFont;
                this.ForeColor = GetNumberColor(_cell.AdjacentMineCount);
            }
            else
            {
                // Empty cell
                this.Text = "";
                this.Font = NumberFont;
            }
        }

        /// <summary>
        /// Updates appearance for flagged cells
        /// </summary>
        private void UpdateFlaggedAppearance()
        {
            this.FlatStyle = FlatStyle.Standard;
            this.BackColor = Color.Yellow;
            this.ForeColor = Color.Red;
            this.Text = "🚩";
            this.Font = FlagFont;
        }

        /// <summary>
        /// Updates appearance for unrevealed cells
        /// </summary>
        private void UpdateUnrevealedAppearance()
        {
            this.FlatStyle = FlatStyle.Standard;
            this.BackColor = SystemColors.Control;
            this.ForeColor = Color.Black;
            this.Text = "";
            this.Font = NumberFont;
        }

        /// <summary>
        /// Gets the appropriate color for a mine count number
        /// </summary>
        /// <param name="count">Mine count (1-8)</param>
        /// <returns>Color for the number</returns>
        private Color GetNumberColor(int count)
        {
            if (count >= 1 && count <= NumberColors.Length)
            {
                return NumberColors[count - 1];
            }
            return Color.Black;
        }

        /// <summary>
        /// Updates all cell appearances in the parent form (used after flood-fill)
        /// </summary>
        private void UpdateAllCellAppearances()
        {
            // Find the parent panel and update all CellButton controls
            var parent = this.Parent;
            if (parent != null)
            {
                foreach (Control control in parent.Controls)
                {
                    if (control is CellButton cellButton)
                    {
                        cellButton.UpdateAppearance();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the row position of this cell
        /// </summary>
        public int Row => _row;

        /// <summary>
        /// Gets the column position of this cell
        /// </summary>
        public int Col => _col;

        /// <summary>
        /// Gets the underlying cell model
        /// </summary>
        public Cell Cell => _cell;

        /// <summary>
        /// Disposes of resources used by this cell button
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Remove event handlers to prevent memory leaks
                this.MouseDown -= OnMouseDown;
                this.MouseUp -= OnMouseUp;
            }
            base.Dispose(disposing);
        }
    }
}