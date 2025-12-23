namespace Minesweeper.Models
{
    /// <summary>
    /// Configuration structure for different difficulty levels
    /// </summary>
    public struct DifficultyLevel
    {
        /// <summary>
        /// Number of rows in the game board
        /// </summary>
        public int Rows { get; set; }

        /// <summary>
        /// Number of columns in the game board
        /// </summary>
        public int Cols { get; set; }

        /// <summary>
        /// Number of mines to place on the board
        /// </summary>
        public int MineCount { get; set; }

        /// <summary>
        /// Name of the difficulty level
        /// </summary>
        public string Name { get; set; }

        public DifficultyLevel(int rows, int cols, int mineCount, string name)
        {
            Rows = rows;
            Cols = cols;
            MineCount = mineCount;
            Name = name;
        }

        /// <summary>
        /// Beginner difficulty: 9x9 with 10 mines
        /// </summary>
        public static DifficultyLevel Beginner => new(9, 9, 10, "Beginner");

        /// <summary>
        /// Intermediate difficulty: 16x16 with 40 mines
        /// </summary>
        public static DifficultyLevel Intermediate => new(16, 16, 40, "Intermediate");

        /// <summary>
        /// Expert difficulty: 30x16 with 99 mines
        /// </summary>
        public static DifficultyLevel Expert => new(30, 16, 99, "Expert");
    }
}