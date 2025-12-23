namespace Minesweeper.Models
{
    /// <summary>
    /// Represents the current state of the minesweeper game
    /// </summary>
    public enum GameState
    {
        /// <summary>
        /// Game is currently in progress
        /// </summary>
        Playing,

        /// <summary>
        /// Player has successfully revealed all non-mine cells
        /// </summary>
        Won,

        /// <summary>
        /// Player has revealed a mine and lost the game
        /// </summary>
        Lost
    }
}