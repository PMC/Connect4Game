# Connect 4 Game

A command-line implementation of the classic Connect 4 game with Human or AI opponents.

## Table of Contents

- [Features](#features)
- [Game Modes](#game-modes)
- [Installation](#installation)
- [Usage](#usage)
- [Game Rules](#game-rules)
- [AI Implementation](#ai-implementation)
- [Project Structure](#project-structure)
- [License](#license)

## Features

- Play against another human player
- Play against AI opponents with different strategies:
  - Random AI (simple random moves)
  - Minimax AI (advanced strategic decision making)(TODO)
- Clean console interface
- Win detection for all possible winning combinations
- Tie game detection
- Input validation and error handling
- Responsive game board display

## Game Modes

### 1. Human vs Human

Play against another person on the same machine.

### 2. Human vs AI (Random)

Play against a computer opponent that makes random valid moves.

### 3. Human vs AI (Minimax)(TODO)

Play against an advanced AI using minimax algorithm with alpha-beta pruning for optimal moves.

## Installation

This is a .NET Console Application that requires the .NET SDK to run.

1. Clone or download this repository
2. Navigate to the project directory
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. Build the project:
   ```bash
   dotnet build
   ```

## Usage

Run the application:

```bash
dotnet run
```

1. Choose a game mode from the menu (1-4)
2. Players take turns dropping pieces into columns (1-7)
3. First player to connect 4 pieces horizontally, vertically, or diagonally wins
4. Press any key to continue after each game

## Game Rules

Connect 4 is played on a 6×7 grid where:

- Players alternate turns dropping colored discs into columns
- Pieces fall to the lowest available position in the column
- The first player to connect four of their color discs horizontally, vertically, or diagonally wins
- If all spaces are filled without a winner, it's a tie

## AI Implementation

### Random AI

Makes random valid moves. Simple but unpredictable strategy.

### Minimax AI (Advanced)(**TODO**)

Uses the minimax algorithm with alpha-beta pruning to evaluate possible future game states and choose optimal moves:

## Project Structure

```csharp
Connect4Game/
├── Program.cs          // Main game logic and entry point
└── README.md          // This documentation file
```

### Key Components:

**Core Game Logic**

- `InitializeBoard()` - Sets up empty board
- `PrintBoard()` - Displays current game state
- `DropPiece()` - Places piece in column
- `CheckWinner()` - Detects win conditions
- `IsBoardFull()` - Checks for tie games

**AI Implementation**

- `GetRandomMove()` - Returns random valid column
- `GetBestMove()` - Uses minimax algorithm to determine best move
- `Minimax()` - Recursive minimax implementation with alpha-beta pruning

## Technical Details

### Game Board Representation

The board is represented as a 2D character array:

- Empty cells: `'.'`
- Player 1 (X): `'X'`
- Player 2 (O): `'O'`

### Input Validation

All user inputs are validated for range and format before processing.

### Win Detection

Checks all possible winning combinations in four directions:

- Horizontal sequences of 4
- Vertical sequences of 4
- Diagonal sequences of 4 (both directions)

## Contributing

Contributions welcome! Please submit pull requests or create issues for bugs, feature requests, or improvements to the AI strategy.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

---

_Created with ❤️ and .NET_
