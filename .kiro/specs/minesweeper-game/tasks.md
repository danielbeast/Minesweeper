# Implementation Plan: Minesweeper Game

## Overview

Implementation of a classic Minesweeper game in C# using Windows Forms for the user interface. The implementation follows the MVC architecture defined in the design document with clear separation between game logic, state management, and presentation.

## Tasks

- [x] 1. Set up project structure and core data models
  - Create C# Windows Forms project
  - Define Cell class with mine, revealed, flagged, and adjacent count properties
  - Define GameState enumeration (Playing, Won, Lost)
  - Define DifficultyLevel configuration structure
  - _Requirements: 1.1, 1.5, 1.6, 1.7_

- [x] 1.1 Write property test for board dimensions
  - **Property 1: Board Dimensions Match Configuration**
  - **Validates: Requirements 1.1**

- [x] 2. Implement Board class with mine placement
  - [x] 2.1 Create Board class with 2D Cell array
    - Implement board initialization with specified dimensions
    - Create methods for coordinate validation and bounds checking
    - _Requirements: 1.1_

  - [x] 2.2 Implement mine placement algorithm
    - Create random mine distribution using Fisher-Yates shuffle
    - Ensure no duplicate mine placement in same cell
    - Implement safe first-click area (exclude first click and neighbors)
    - _Requirements: 1.2, 1.3_

  - [x] 2.3 Write property test for mine placement
    - **Property 2: Exact Mine Count Placement**
    - **Validates: Requirements 1.2, 1.3**

  - [x] 2.4 Implement adjacent mine count calculation
    - Calculate mine counts for all non-mine cells
    - Implement GetAdjacentCells helper method
    - _Requirements: 1.4_

  - [x] 2.5 Write property test for adjacent mine counts
    - **Property 3: Adjacent Mine Count Accuracy**
    - **Validates: Requirements 1.4**

- [x] 3. Implement cell revelation and flood-fill algorithm
  - [x] 3.1 Create cell revelation methods
    - Implement RevealCell method with state validation
    - Handle mine revelation and game loss detection
    - _Requirements: 2.1, 2.2, 4.1_

  - [x] 3.2 Write property test for mine revelation
    - **Property 5: Mine Revelation Triggers Loss**
    - **Validates: Requirements 2.2, 4.1**

  - [x] 3.3 Implement flood-fill algorithm for empty cells
    - Create recursive FloodFillReveal method with visited tracking
    - Ensure proper boundary checking and termination conditions
    - Handle automatic revelation of connected empty regions
    - _Requirements: 2.3_

  - [x] 3.4 Write property test for flood-fill completeness
    - **Property 6: Flood-Fill Completeness**
    - **Validates: Requirements 2.3**

  - [x] 3.5 Implement click validation and idempotence
    - Prevent revelation of already revealed cells
    - Prevent revelation of flagged cells
    - _Requirements: 2.5, 2.6, 3.3_

  - [x] 3.6 Write property test for cell revelation idempotence
    - **Property 4: Cell Revelation Idempotence**
    - **Validates: Requirements 2.5**

  - [x] 3.7 Write property test for flagged cell protection
    - **Property 7: Flagged Cell Protection**
    - **Validates: Requirements 2.6, 3.3**

- [x] 4. Checkpoint - Ensure core game logic tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [x] 5. Implement flagging system
  - [x] 5.1 Create flag toggle functionality
    - Implement ToggleFlag method for unrevealed cells
    - Handle flag placement and removal with right-click
    - _Requirements: 3.1, 3.2_

  - [x] 5.2 Write property test for flag toggle round-trip
    - **Property 8: Flag Toggle Round-Trip**
    - **Validates: Requirements 3.1, 3.2**

  - [x] 5.3 Implement remaining mine count tracking
    - Calculate and maintain remaining mine count (total mines - flags)
    - Update count when flags are added or removed
    - _Requirements: 3.5, 5.6_

  - [x] 5.4 Write property test for remaining mine count accuracy
    - **Property 9: Remaining Mine Count Accuracy**
    - **Validates: Requirements 3.5, 5.6**

- [x] 6. Implement GameModel class for state management
  - [x] 6.1 Create GameModel with win/loss detection
    - Implement IsGameWon method (all non-mine cells revealed)
    - Implement IsGameLost method (mine revealed)
    - Track current game state and transitions
    - _Requirements: 4.1, 4.2_

  - [x] 6.2 Write property test for win condition detection
    - **Property 10: Win Condition Detection**
    - **Validates: Requirements 4.2**

  - [x] 6.3 Implement game completion behaviors
    - Reveal all mines when game is lost
    - Auto-flag remaining mines when game is won
    - Prevent further actions when game is complete
    - _Requirements: 4.3, 4.4, 4.5_

  - [x] 6.4 Write property test for loss reveals all mines
    - **Property 11: Loss Reveals All Mines**
    - **Validates: Requirements 4.3**

  - [x] 6.5 Write property test for victory auto-flags mines
    - **Property 12: Victory Auto-Flags Mines**
    - **Validates: Requirements 4.4**

  - [x] 6.6 Write property test for game completion prevents actions
    - **Property 13: Game Completion Prevents Actions**
    - **Validates: Requirements 4.5**

- [x] 7. Create Windows Forms UI components
  - [x] 7.1 Design main game form layout
    - Create main form with game board area
    - Add mine counter display
    - Add game status indicator
    - Add reset button
    - _Requirements: 5.1, 5.6, 5.7, 6.4_

  - [x] 7.2 Implement custom cell button controls
    - Create custom button class for game cells
    - Implement visual states (unrevealed, revealed, flagged, mine)
    - Handle left-click and right-click events
    - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5_

  - [x] 7.3 Implement board renderer
    - Create grid layout of cell buttons
    - Update cell appearances based on game state
    - Handle dynamic board sizing for different difficulties
    - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5_

- [x] 8. Implement GameController for coordination
  - [x] 8.1 Create GameController class
    - Initialize game with specified difficulty
    - Handle user input events from UI
    - Coordinate between GameModel and UI updates
    - _Requirements: 1.5, 1.6, 1.7, 2.1, 3.1_

  - [x] 8.2 Implement event handling
    - Handle cell left-click events (revelation)
    - Handle cell right-click events (flagging)
    - Update UI in response to game state changes
    - _Requirements: 2.1, 2.2, 3.1, 3.2_

  - [x] 8.3 Implement game reset functionality
    - Create new game with same difficulty settings
    - Reset game state to playing
    - Update UI to reflect new board state
    - _Requirements: 6.1, 6.2, 6.3_

  - [x] 8.4 Write property test for reset preserves configuration
    - **Property 14: Reset Preserves Configuration**
    - **Validates: Requirements 6.1**

  - [x] 8.5 Write property test for reset restores playing state
    - **Property 15: Reset Restores Playing State**
    - **Validates: Requirements 6.2**

- [x] 9. Implement difficulty selection and game initialization
  - [x] 9.1 Create difficulty selection UI
    - Add menu or buttons for beginner/intermediate/expert
    - Implement difficulty configuration switching
    - _Requirements: 1.5, 1.6, 1.7_

  - [x] 9.2 Implement game initialization
    - Start new games with selected difficulty
    - Initialize board, model, and UI components
    - Handle first-click mine avoidance
    - _Requirements: 1.1, 1.2, 1.3, 1.4_

- [x] 9.3 Write unit tests for difficulty configurations
  - Test beginner: 9x9 with 10 mines
  - Test intermediate: 16x16 with 40 mines  
  - Test expert: 30x16 with 99 mines
  - _Requirements: 1.5, 1.6, 1.7_

- [x] 10. Integration and final testing
  - [x] 10.1 Wire all components together
    - Connect GameController, GameModel, Board, and UI
    - Ensure proper event flow and state synchronization
    - Test complete game workflows
    - _Requirements: All requirements_

  - [x] 10.2 Write integration tests
    - Test complete game scenarios (win, loss, reset)
    - Test user interaction sequences
    - Test edge cases and boundary conditions
    - _Requirements: All requirements_

- [x] 11. Final checkpoint - Ensure all tests pass
  - Ensure all tests pass, ask the user if questions arise.

## Notes

- Tasks include comprehensive property-based tests and unit tests as required components
- Each task references specific requirements for traceability
- Property tests validate universal correctness properties using C# property-based testing framework (FsCheck)
- Unit tests validate specific examples and edge cases
- Checkpoints ensure incremental validation throughout development
- The implementation uses Windows Forms for simplicity but can be adapted to WPF or other UI frameworks