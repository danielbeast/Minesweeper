namespace Minesweeper.Models
{
    /// <summary>
    /// Represents an individual cell on the minesweeper game board
    /// </summary>
    public class Cell
    {
        /// <summary>
        /// Whether this cell contains a mine
        /// </summary>
        public bool HasMine { get; set; }

        /// <summary>
        /// Whether this cell has been revealed by the player
        /// </summary>
        public bool IsRevealed { get; set; }

        /// <summary>
        /// Whether this cell has been flagged by the player
        /// </summary>
        public bool IsFlagged { get; set; }

        /// <summary>
        /// The number of mines in adjacent cells (0-8)
        /// </summary>
        public int AdjacentMineCount { get; set; }

        /// <summary>
        /// Row position of this cell on the board
        /// </summary>
        public int Row { get; set; }

        /// <summary>
        /// Column position of this cell on the board
        /// </summary>
        public int Col { get; set; }

        public Cell(int row, int col)
        {
            Row = row;
            Col = col;
            HasMine = false;
            IsRevealed = false;
            IsFlagged = false;
            AdjacentMineCount = 0;
        }
    }
}