# Minesweeper - Portable Release

This directory contains portable, self-contained executables of the Minesweeper game that can run on Windows systems without requiring .NET installation.

## Available Builds

### Windows x64 (64-bit) - `publish/Minesweeper.exe`
- **Size**: ~170 MB
- **Target**: Modern 64-bit Windows systems (Windows 10/11, Windows Server 2016+)
- **Recommended**: This is the most common architecture for modern PCs

### Windows x86 (32-bit) - `publish-x86/Minesweeper.exe`
- **Size**: ~159 MB  
- **Target**: Older 32-bit Windows systems or compatibility mode
- **Use case**: Legacy systems or when 32-bit compatibility is required

### Windows ARM64 - `publish-arm64/Minesweeper.exe`
- **Size**: ~186 MB
- **Target**: ARM64-based Windows devices (Surface Pro X, Windows on ARM)
- **Use case**: Modern ARM-based Windows devices

## How to Run

1. Download the appropriate executable for your system architecture
2. Double-click the `Minesweeper.exe` file to launch the game
3. No installation or .NET runtime required - everything is bundled

## Game Features

- Classic Minesweeper gameplay with three difficulty levels:
  - **Beginner**: 9×9 grid with 10 mines
  - **Intermediate**: 16×16 grid with 40 mines  
  - **Expert**: 30×16 grid with 99 mines
- Left-click to reveal cells
- Right-click to flag/unflag suspected mines
- Auto-reveal connected empty areas
- Mine counter and game status display
- Reset functionality to start new games

## Technical Details

- Built with .NET 8.0 and Windows Forms
- Self-contained deployment includes all dependencies
- Single-file executable with ReadyToRun optimization
- Comprehensive test coverage with property-based testing
- Full MVC architecture with separation of concerns

## System Requirements

- Windows 10 version 1607 or later
- No additional software installation required
- Minimal system resources needed

The executable will run integration tests on startup to ensure all components are working correctly, then launch the main game interface.