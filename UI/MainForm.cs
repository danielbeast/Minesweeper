using System;
using System.Drawing;
using System.Windows.Forms;
using Minesweeper.Models;
using Minesweeper.Controllers;

namespace Minesweeper.UI
{
    /// <summary>
    /// Main game form that displays the minesweeper game interface
    /// </summary>
    public partial class MainForm : Form
    {
        private Panel _gamePanel = null!;
        private Label _mineCountLabel = null!;
        private Label _gameStatusLabel = null!;
        private Button _resetButton = null!;
        private MenuStrip _menuStrip = null!;
        private ToolStripMenuItem _gameMenuItem = null!;
        private ToolStripMenuItem _difficultyMenuItem = null!;
        
        // Game components
        private GameController _gameController = null!;
        private BoardRenderer? _boardRenderer;
        
        // Current difficulty
        private DifficultyLevel _currentDifficulty = DifficultyLevel.Beginner;

        public MainForm()
        {
            InitializeComponent();
            InitializeGameController();
            InitializeNewGame();
        }

        /// <summary>
        /// Initializes the game controller and sets up event handlers
        /// </summary>
        private void InitializeGameController()
        {
            _gameController = new GameController();
            
            // Subscribe to game controller events
            _gameController.GameStateChanged += OnGameStateChanged;
            _gameController.MineCountChanged += OnMineCountChanged;
            _gameController.BoardUpdated += OnBoardUpdated;
        }

        /// <summary>
        /// Initializes the form components and layout
        /// </summary>
        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Minesweeper";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.LightGray;
            
            // Create menu strip
            CreateMenuStrip();
            
            // Create status panel at top
            CreateStatusPanel();
            
            // Create game panel for board
            CreateGamePanel();
            
            // Set initial form size
            UpdateFormSize();
        }

        /// <summary>
        /// Creates the menu strip with game options
        /// </summary>
        private void CreateMenuStrip()
        {
            _menuStrip = new MenuStrip();
            
            // Game menu
            _gameMenuItem = new ToolStripMenuItem("Game");
            
            var newGameItem = new ToolStripMenuItem("New Game");
            newGameItem.Click += (s, e) => ResetGame();
            newGameItem.ShortcutKeys = Keys.F2;
            
            var exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) => this.Close();
            
            _gameMenuItem.DropDownItems.Add(newGameItem);
            _gameMenuItem.DropDownItems.Add(new ToolStripSeparator());
            _gameMenuItem.DropDownItems.Add(exitItem);
            
            // Difficulty menu
            _difficultyMenuItem = new ToolStripMenuItem("Difficulty");
            
            var beginnerItem = new ToolStripMenuItem("Beginner (9x9, 10 mines)");
            beginnerItem.Click += (s, e) => ChangeDifficulty(DifficultyLevel.Beginner);
            beginnerItem.Checked = true;
            
            var intermediateItem = new ToolStripMenuItem("Intermediate (16x16, 40 mines)");
            intermediateItem.Click += (s, e) => ChangeDifficulty(DifficultyLevel.Intermediate);
            
            var expertItem = new ToolStripMenuItem("Expert (30x16, 99 mines)");
            expertItem.Click += (s, e) => ChangeDifficulty(DifficultyLevel.Expert);
            
            _difficultyMenuItem.DropDownItems.Add(beginnerItem);
            _difficultyMenuItem.DropDownItems.Add(intermediateItem);
            _difficultyMenuItem.DropDownItems.Add(expertItem);
            
            _menuStrip.Items.Add(_gameMenuItem);
            _menuStrip.Items.Add(_difficultyMenuItem);
            
            this.MainMenuStrip = _menuStrip;
            this.Controls.Add(_menuStrip);
        }

        /// <summary>
        /// Creates the status panel with mine counter, game status, and reset button
        /// </summary>
        private void CreateStatusPanel()
        {
            var statusPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.Silver,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Mine counter label
            _mineCountLabel = new Label
            {
                Text = "Mines: 10",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(10, 20)
            };

            // Game status label
            _gameStatusLabel = new Label
            {
                Text = "Playing",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Blue,
                AutoSize = true,
                Location = new Point(150, 20)
            };

            // Reset button
            _resetButton = new Button
            {
                Text = "😊",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(300, 10),
                BackColor = Color.Yellow,
                FlatStyle = FlatStyle.Standard
            };
            _resetButton.Click += (s, e) => ResetGame();

            statusPanel.Controls.Add(_mineCountLabel);
            statusPanel.Controls.Add(_gameStatusLabel);
            statusPanel.Controls.Add(_resetButton);

            this.Controls.Add(statusPanel);
        }

        /// <summary>
        /// Creates the game panel that will contain the board
        /// </summary>
        private void CreateGamePanel()
        {
            _gamePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gray,
                BorderStyle = BorderStyle.Fixed3D,
                AutoScroll = true
            };

            this.Controls.Add(_gamePanel);
        }

        /// <summary>
        /// Updates the form size based on current difficulty
        /// </summary>
        private void UpdateFormSize()
        {
            // Calculate required size based on board dimensions
            int cellSize = 25; // Size of each cell button
            int boardWidth = _currentDifficulty.Cols * cellSize;
            int boardHeight = _currentDifficulty.Rows * cellSize;
            
            // Add padding for status panel, menu, and borders
            int totalWidth = Math.Max(400, boardWidth + 40); // Minimum width of 400
            int totalHeight = boardHeight + 120; // 60 for status panel + 30 for menu + 30 for borders
            
            this.ClientSize = new Size(totalWidth, totalHeight);
        }

        /// <summary>
        /// Initializes a new game with the current difficulty
        /// </summary>
        private void InitializeNewGame()
        {
            // Clear existing board renderer
            _boardRenderer?.Dispose();
            
            // Start new game through controller
            _gameController.StartNewGame(_currentDifficulty);
            
            // Create board renderer
            if (_gameController.GameModel != null)
            {
                _boardRenderer = new BoardRenderer(_gamePanel, _gameController.GameModel, _gameController);
                
                // Initialize the controller with UI components
                _gameController.Initialize(this, _boardRenderer);
            }
            
            // Update UI
            UpdateMineCount();
            UpdateGameStatus();
            UpdateFormSize();
        }

        /// <summary>
        /// Resets the game with the current difficulty
        /// </summary>
        private void ResetGame()
        {
            // Use GameController to reset the game
            _gameController.ResetGame(_currentDifficulty);
            
            // Recreate board renderer with new game model
            _boardRenderer?.Dispose();
            if (_gameController.GameModel != null)
            {
                _boardRenderer = new BoardRenderer(_gamePanel, _gameController.GameModel, _gameController);
                _gameController.Initialize(this, _boardRenderer);
            }
            
            // Reset button appearance
            _resetButton.Text = "😊";
            
            // Update form size in case difficulty changed
            UpdateFormSize();
        }

        /// <summary>
        /// Changes the difficulty level and starts a new game
        /// </summary>
        /// <param name="difficulty">New difficulty level</param>
        private void ChangeDifficulty(DifficultyLevel difficulty)
        {
            _currentDifficulty = difficulty;
            
            // Update menu checkmarks
            foreach (ToolStripMenuItem item in _difficultyMenuItem.DropDownItems)
            {
                if (item?.Text != null)
                {
                    item.Checked = item.Text.Contains(difficulty.Name);
                }
            }
            
            ResetGame();
        }

        /// <summary>
        /// Updates the mine count display
        /// </summary>
        public void UpdateMineCount()
        {
            int remaining = _gameController.GetRemainingMineCount();
            _mineCountLabel.Text = $"Mines: {remaining:D3}";
        }

        /// <summary>
        /// Updates the game status display
        /// </summary>
        public void UpdateGameStatus()
        {
            var currentState = _gameController.GetCurrentGameState();

            switch (currentState)
            {
                case GameState.Playing:
                    _gameStatusLabel.Text = "Playing";
                    _gameStatusLabel.ForeColor = Color.Blue;
                    _resetButton.Text = "😊";
                    break;
                case GameState.Won:
                    _gameStatusLabel.Text = "You Win!";
                    _gameStatusLabel.ForeColor = Color.Green;
                    _resetButton.Text = "😎";
                    break;
                case GameState.Lost:
                    _gameStatusLabel.Text = "Game Over";
                    _gameStatusLabel.ForeColor = Color.Red;
                    _resetButton.Text = "😵";
                    break;
            }
        }

        /// <summary>
        /// Event handler for game state changes
        /// </summary>
        private void OnGameStateChanged(object? sender, EventArgs e)
        {
            UpdateGameStatus();
        }

        /// <summary>
        /// Event handler for mine count changes
        /// </summary>
        private void OnMineCountChanged(object? sender, EventArgs e)
        {
            UpdateMineCount();
        }

        /// <summary>
        /// Event handler for board updates
        /// </summary>
        private void OnBoardUpdated(object? sender, EventArgs e)
        {
            _boardRenderer?.UpdateAllCells();
        }

        /// <summary>
        /// Gets the current game controller
        /// </summary>
        public GameController GameController => _gameController;

        /// <summary>
        /// Gets the current game model (for backward compatibility)
        /// </summary>
        public GameModel? GameModel => _gameController.GameModel;

        /// <summary>
        /// Gets the current difficulty level
        /// </summary>
        public DifficultyLevel CurrentDifficulty => _currentDifficulty;
    }
}