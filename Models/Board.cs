using Minesweeper.Models;

namespace Minesweeper.Models
{
    /// <summary>
    /// Represents the minesweeper game board
    /// </summary>
    public class Board
    {
        private readonly Cell[,] _cells;
        private readonly int _rows;
        private readonly int _cols;
        private int _totalMineCount;

        /// <summary>
        /// Number of rows in the board
        /// </summary>
        public int Rows => _rows;

        /// <summary>
        /// Number of columns in the board
        /// </summary>
        public int Cols => _cols;

        /// <summary>
        /// Total number of mines on the board
        /// </summary>
        public int TotalMineCount => _totalMineCount;

        /// <summary>
        /// Gets the cell at the specified position
        /// </summary>
        public Cell this[int row, int col] => _cells[row, col];

        /// <summary>
        /// Creates a new board with the specified dimensions
        /// </summary>
        public Board(int rows, int cols)
        {
            _rows = rows;
            _cols = cols;
            _cells = new Cell[rows, cols];

            // Initialize all cells
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    _cells[row, col] = new Cell(row, col);
                }
            }
        }

        /// <summary>
        /// Creates a new board using difficulty configuration
        /// </summary>
        public Board(DifficultyLevel difficulty) : this(difficulty.Rows, difficulty.Cols)
        {
        }

        /// <summary>
        /// Validates if the given coordinates are within board bounds
        /// </summary>
        /// <param name="row">Row coordinate to validate</param>
        /// <param name="col">Column coordinate to validate</param>
        /// <returns>True if coordinates are valid, false otherwise</returns>
        public bool IsValidCoordinate(int row, int col)
        {
            return row >= 0 && row < _rows && col >= 0 && col < _cols;
        }

        /// <summary>
        /// Checks if the given coordinates are within board bounds
        /// </summary>
        /// <param name="row">Row coordinate to check</param>
        /// <param name="col">Column coordinate to check</param>
        /// <returns>True if coordinates are within bounds, false otherwise</returns>
        public bool IsInBounds(int row, int col)
        {
            return IsValidCoordinate(row, col);
        }

        /// <summary>
        /// Places mines randomly on the board using Fisher-Yates shuffle algorithm
        /// </summary>
        /// <param name="mineCount">Number of mines to place</param>
        /// <param name="firstClickRow">Row of first click to exclude from mine placement</param>
        /// <param name="firstClickCol">Column of first click to exclude from mine placement</param>
        public void PlaceMines(int mineCount, int firstClickRow = -1, int firstClickCol = -1)
        {
            // Clear any existing mines
            ClearMines();

            // Create list of all possible positions
            var availablePositions = new List<(int row, int col)>();
            
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    // Exclude first click position and its neighbors for safe start
                    if (IsSafeFromFirstClick(row, col, firstClickRow, firstClickCol))
                    {
                        availablePositions.Add((row, col));
                    }
                }
            }

            // Ensure we don't try to place more mines than available positions
            int actualMineCount = Math.Min(mineCount, availablePositions.Count);

            // Use Fisher-Yates shuffle to randomly select mine positions
            var random = new Random();
            for (int i = 0; i < actualMineCount; i++)
            {
                // Pick random position from remaining available positions
                int randomIndex = random.Next(i, availablePositions.Count);
                
                // Swap current position with randomly selected position
                (availablePositions[i], availablePositions[randomIndex]) = 
                    (availablePositions[randomIndex], availablePositions[i]);
                
                // Place mine at the selected position
                var (row, col) = availablePositions[i];
                _cells[row, col].HasMine = true;
            }

            // Update total mine count
            _totalMineCount = actualMineCount;
        }

        /// <summary>
        /// Determines if a position is safe from first click (not the first click or its neighbors)
        /// </summary>
        /// <param name="row">Row to check</param>
        /// <param name="col">Column to check</param>
        /// <param name="firstClickRow">First click row (-1 if no first click)</param>
        /// <param name="firstClickCol">First click column (-1 if no first click)</param>
        /// <returns>True if position is safe for mine placement</returns>
        private bool IsSafeFromFirstClick(int row, int col, int firstClickRow, int firstClickCol)
        {
            // If no first click specified, all positions are safe
            if (firstClickRow == -1 || firstClickCol == -1)
                return true;

            // Check if position is the first click or adjacent to it
            int rowDiff = Math.Abs(row - firstClickRow);
            int colDiff = Math.Abs(col - firstClickCol);
            
            // Exclude first click position and all 8 adjacent cells
            return rowDiff > 1 || colDiff > 1;
        }

        /// <summary>
        /// Clears all mines from the board
        /// </summary>
        private void ClearMines()
        {
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    _cells[row, col].HasMine = false;
                }
            }
            _totalMineCount = 0;
        }

        /// <summary>
        /// Calculates adjacent mine counts for all non-mine cells
        /// </summary>
        public void CalculateAdjacentMineCounts()
        {
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    if (!_cells[row, col].HasMine)
                    {
                        _cells[row, col].AdjacentMineCount = CountAdjacentMines(row, col);
                    }
                }
            }
        }

        /// <summary>
        /// Counts the number of mines in cells adjacent to the specified position
        /// </summary>
        /// <param name="row">Row of the cell to check around</param>
        /// <param name="col">Column of the cell to check around</param>
        /// <returns>Number of mines in adjacent cells (0-8)</returns>
        private int CountAdjacentMines(int row, int col)
        {
            int count = 0;
            var adjacentCells = GetAdjacentCells(row, col);
            
            foreach (var (adjRow, adjCol) in adjacentCells)
            {
                if (_cells[adjRow, adjCol].HasMine)
                {
                    count++;
                }
            }
            
            return count;
        }

        /// <summary>
        /// Gets all valid adjacent cell coordinates for the specified position
        /// </summary>
        /// <param name="row">Row of the center cell</param>
        /// <param name="col">Column of the center cell</param>
        /// <returns>List of valid adjacent cell coordinates</returns>
        public List<(int row, int col)> GetAdjacentCells(int row, int col)
        {
            var adjacentCells = new List<(int row, int col)>();
            
            // Check all 8 directions around the cell
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    // Skip the center cell itself
                    if (dr == 0 && dc == 0)
                        continue;
                    
                    int adjRow = row + dr;
                    int adjCol = col + dc;
                    
                    // Only include valid coordinates within board bounds
                    if (IsValidCoordinate(adjRow, adjCol))
                    {
                        adjacentCells.Add((adjRow, adjCol));
                    }
                }
            }
            
            return adjacentCells;
        }

        /// <summary>
        /// Reveals a cell at the specified position with state validation
        /// </summary>
        /// <param name="row">Row of the cell to reveal</param>
        /// <param name="col">Column of the cell to reveal</param>
        /// <returns>True if cell was successfully revealed, false if invalid or already revealed</returns>
        public bool RevealCell(int row, int col)
        {
            // Validate coordinates
            if (!IsValidCoordinate(row, col))
                return false;

            var cell = _cells[row, col];

            // Cannot reveal already revealed cells
            if (cell.IsRevealed)
                return false;

            // Cannot reveal flagged cells
            if (cell.IsFlagged)
                return false;

            // Reveal the cell
            cell.IsRevealed = true;

            return true;
        }

        /// <summary>
        /// Checks if revealing a cell would trigger a mine (game loss)
        /// </summary>
        /// <param name="row">Row of the cell to check</param>
        /// <param name="col">Column of the cell to check</param>
        /// <returns>True if the cell contains a mine</returns>
        public bool WouldRevealMine(int row, int col)
        {
            if (!IsValidCoordinate(row, col))
                return false;

            return _cells[row, col].HasMine;
        }

        /// <summary>
        /// Checks if a cell can be revealed (not already revealed and not flagged)
        /// </summary>
        /// <param name="row">Row of the cell to check</param>
        /// <param name="col">Column of the cell to check</param>
        /// <returns>True if the cell can be revealed</returns>
        public bool CanRevealCell(int row, int col)
        {
            if (!IsValidCoordinate(row, col))
                return false;

            var cell = _cells[row, col];
            return !cell.IsRevealed && !cell.IsFlagged;
        }

        /// <summary>
        /// Reveals a cell and automatically reveals connected empty regions using flood-fill
        /// </summary>
        /// <param name="row">Row of the cell to reveal</param>
        /// <param name="col">Column of the cell to reveal</param>
        /// <returns>True if cell was successfully revealed, false if invalid or already revealed</returns>
        public bool RevealCellWithFloodFill(int row, int col)
        {
            // First reveal the initial cell
            if (!RevealCell(row, col))
                return false;

            // If the revealed cell is empty (adjacent mine count = 0), start flood-fill
            var cell = _cells[row, col];
            if (cell.AdjacentMineCount == 0)
            {
                var visited = new HashSet<(int, int)>();
                FloodFillReveal(row, col, visited);
            }

            return true;
        }

        /// <summary>
        /// Recursive flood-fill algorithm to reveal connected empty regions
        /// </summary>
        /// <param name="row">Row of the cell to process</param>
        /// <param name="col">Column of the cell to process</param>
        /// <param name="visited">Set of already visited cells to prevent infinite recursion</param>
        private void FloodFillReveal(int row, int col, HashSet<(int, int)> visited)
        {
            // Base cases: bounds check, already visited, already revealed, or flagged
            if (!IsValidCoordinate(row, col) || 
                visited.Contains((row, col)) || 
                _cells[row, col].IsRevealed || 
                _cells[row, col].IsFlagged)
            {
                return;
            }

            // Mark as visited to prevent revisiting
            visited.Add((row, col));

            // Reveal the current cell
            _cells[row, col].IsRevealed = true;

            // Continue flood-fill only for empty cells (adjacentMineCount === 0)
            // But we should reveal numbered cells adjacent to empty cells too
            if (_cells[row, col].AdjacentMineCount == 0)
            {
                // Get all adjacent cells and recursively reveal them
                var adjacentCells = GetAdjacentCells(row, col);
                foreach (var (adjRow, adjCol) in adjacentCells)
                {
                    FloodFillReveal(adjRow, adjCol, visited);
                }
            }
        }

        /// <summary>
        /// Toggles the flag state of a cell (for right-click functionality)
        /// </summary>
        /// <param name="row">Row of the cell to toggle flag</param>
        /// <param name="col">Column of the cell to toggle flag</param>
        /// <returns>True if flag was successfully toggled, false if invalid or already revealed</returns>
        public bool ToggleFlag(int row, int col)
        {
            // Validate coordinates
            if (!IsValidCoordinate(row, col))
                return false;

            var cell = _cells[row, col];

            // Cannot flag already revealed cells
            if (cell.IsRevealed)
                return false;

            // Toggle the flag state
            cell.IsFlagged = !cell.IsFlagged;

            return true;
        }

        /// <summary>
        /// Calculates the remaining mine count (total mines minus flags placed)
        /// </summary>
        /// <returns>Number of mines remaining to be found</returns>
        public int GetRemainingMineCount()
        {
            int flagCount = 0;
            
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    if (_cells[row, col].IsFlagged)
                    {
                        flagCount++;
                    }
                }
            }
            
            return _totalMineCount - flagCount;
        }

        /// <summary>
        /// Gets the total number of flags currently placed on the board
        /// </summary>
        /// <returns>Number of flags placed</returns>
        public int GetFlagCount()
        {
            int flagCount = 0;
            
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    if (_cells[row, col].IsFlagged)
                    {
                        flagCount++;
                    }
                }
            }
            
            return flagCount;
        }
    }
}