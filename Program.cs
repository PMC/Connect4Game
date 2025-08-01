using System;
using System.Collections.Generic;
using System.Linq;

namespace Connect4Game
{
    class Program
    {
        // Game constants
        const int ROWS = 6;
        const int COLS = 7;
        const char EMPTY = '.';
        const char PLAYER1 = 'X';
        const char PLAYER2 = 'O';


        static char[,] board = new char[ROWS, COLS];
        static bool isPlayer1Turn = true;
        static Random random = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Connect 4!");
            Console.WriteLine("=====================");

            while (true)
            {
                Console.WriteLine("\nChoose game mode:");
                Console.WriteLine("1. Human vs Human");
                Console.WriteLine("2. Human vs AI (Random)");
                // Console.WriteLine("3. Human vs AI (Minimax)");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayGame(false, false);
                        break;
                    case "2":
                        PlayGame(true, false);
                        break;
                    case "3":
                        //PlayGame(true, true);
                        break;
                    case "4":
                        Console.WriteLine("Thanks for playing!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void PlayGame(bool vsAI, bool useMinimax)
        {
            InitializeBoard();
            bool gameOver = false;

            while (!gameOver)
            {
                PrintBoard();

                int column;
                if (vsAI && !isPlayer1Turn)
                {
                    // AI's turn
                    if (useMinimax)
                    {
                        column = GetBestMove();
                    }
                    else
                    {
                        column = GetRandomMove();
                    }
                    Console.WriteLine($"AI chooses column {column + 1}");
                }
                else
                {
                    // Human player's turn
                    column = GetPlayerInput();
                }

                if (column == -1) return; // User wants to exit

                if (DropPiece(column))
                {
                    // Check for win or tie
                    char winner = CheckWinner();
                    if (winner != EMPTY)
                    {
                        PrintBoard();
                        Console.WriteLine($"Player {winner} wins!");
                        gameOver = true;
                    }
                    else if (IsBoardFull())
                    {
                        PrintBoard();
                        Console.WriteLine("It's a tie!");
                        gameOver = true;
                    }
                    else
                    {
                        // Switch turns
                        isPlayer1Turn = !isPlayer1Turn;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid move! Column is full. Try again.");
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void InitializeBoard()
        {
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    board[i, j] = EMPTY;
                }
            }
            isPlayer1Turn = true;
        }

        static void PrintBoard()
        {
            Console.Clear();

            // Print column numbers
            Console.Write("  ");
            for (int i = 1; i <= COLS; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            // Print top border
            Console.Write("  ");
            for (int i = 0; i < COLS; i++)
            {
                Console.Write("- ");
            }
            Console.WriteLine();

            // Print board rows
            for (int i = 0; i < ROWS; i++)
            {
                Console.Write("| ");
                for (int j = 0; j < COLS; j++)
                {
                    Console.Write(board[i, j] + " ");
                }
                Console.WriteLine("|");
            }

            // Print bottom border
            Console.Write("  ");
            for (int i = 0; i < COLS; i++)
            {
                Console.Write("- ");
            }
            Console.WriteLine();

            // Show current player
            if (isPlayer1Turn)
            {
                Console.WriteLine("Player X's turn");
            }
            else
            {
                Console.WriteLine("Player O's turn");
            }
        }

        static int GetPlayerInput()
        {
            while (true)
            {
                Console.Write("Enter column number (1-7) or 0 to exit: ");
                string input = Console.ReadLine();

                if (input == "0")
                    return -1; // Exit signal

                if (int.TryParse(input, out int column))
                {
                    if (column >= 1 && column <= COLS)
                    {
                        return column - 1; // Convert to 0-based index
                    }
                    else
                    {
                        Console.WriteLine("Column must be between 1 and 7.");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
        }

        static bool DropPiece(int col)
        {
            // Find the lowest empty row in the column
            for (int row = ROWS - 1; row >= 0; row--)
            {
                if (board[row, col] == EMPTY)
                {
                    board[row, col] = isPlayer1Turn ? PLAYER1 : PLAYER2;
                    return true;
                }
            }
            return false; // Column is full
        }

        static char CheckWinner()
        {
            // Check horizontal
            for (int row = 0; row < ROWS; row++)
            {
                for (int col = 0; col <= COLS - 4; col++)
                {
                    if (board[row, col] != EMPTY &&
                        board[row, col] == board[row, col + 1] &&
                        board[row, col] == board[row, col + 2] &&
                        board[row, col] == board[row, col + 3])
                    {
                        return board[row, col];
                    }
                }
            }

            // Check vertical
            for (int row = 0; row <= ROWS - 4; row++)
            {
                for (int col = 0; col < COLS; col++)
                {
                    if (board[row, col] != EMPTY &&
                        board[row, col] == board[row + 1, col] &&
                        board[row, col] == board[row + 2, col] &&
                        board[row, col] == board[row + 3, col])
                    {
                        return board[row, col];
                    }
                }
            }

            // Check diagonal (top-left to bottom-right)
            for (int row = 0; row <= ROWS - 4; row++)
            {
                for (int col = 0; col <= COLS - 4; col++)
                {
                    if (board[row, col] != EMPTY &&
                        board[row, col] == board[row + 1, col + 1] &&
                        board[row, col] == board[row + 2, col + 2] &&
                        board[row, col] == board[row + 3, col + 3])
                    {
                        return board[row, col];
                    }
                }
            }

            // Check diagonal (top-right to bottom-left)
            for (int row = 0; row <= ROWS - 4; row++)
            {
                for (int col = COLS - 1; col >= 3; col--)
                {
                    if (board[row, col] != EMPTY &&
                        board[row, col] == board[row + 1, col - 1] &&
                        board[row, col] == board[row + 2, col - 2] &&
                        board[row, col] == board[row + 3, col - 3])
                    {
                        return board[row, col];
                    }
                }
            }

            return EMPTY; // No winner
        }

        static bool IsBoardFull()
        {
            for (int col = 0; col < COLS; col++)
            {
                if (board[0, col] == EMPTY)
                {
                    return false;
                }
            }
            return true;
        }

        // AI Methods
        static int GetRandomMove()
        {
            List<int> validColumns = new List<int>();

            for (int col = 0; col < COLS; col++)
            {
                if (board[0, col] == EMPTY)
                {
                    validColumns.Add(col);
                }
            }

            if (validColumns.Count == 0) return -1;

            return validColumns[random.Next(validColumns.Count)];
        }

        static int GetBestMove()
        {
            // For simplicity, we'll use a depth of 5 for minimax
            const int MAX_DEPTH = 5;

            int bestScore = int.MinValue;
            int bestColumn = -1;

            for (int col = 0; col < COLS; col++)
            {
                if (board[0, col] == EMPTY)
                {
                    // Try placing in this column
                    DropPiece(col);

                    // Evaluate the move using minimax
                    int score = Minimax(0, false, MAX_DEPTH, int.MinValue, int.MaxValue);

                    // Undo the move
                    UndoMove(col);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestColumn = col;
                    }
                }
            }

            return bestColumn;
        }

        static int Minimax(int depth, bool isMaximizing, int maxDepth, int alpha, int beta)
        {
            // Check for terminal states
            char winner = CheckWinner();
            if (winner == PLAYER1) return -10 + depth; // Player 1 wins
            if (winner == PLAYER2) return 10 - depth;  // AI wins
            if (IsBoardFull() || depth >= maxDepth) return 0; // Tie or max depth

            if (isMaximizing)
            {
                int maxEval = int.MinValue;

                for (int col = 0; col < COLS; col++)
                {
                    if (board[0, col] == EMPTY)
                    {
                        DropPiece(col);
                        int eval = Minimax(depth + 1, false, maxDepth, alpha, beta);
                        UndoMove(col);

                        maxEval = Math.Max(maxEval, eval);
                        alpha = Math.Max(alpha, eval);

                        if (beta <= alpha) break; // Alpha-beta pruning
                    }
                }

                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;

                for (int col = 0; col < COLS; col++)
                {
                    if (board[0, col] == EMPTY)
                    {
                        DropPiece(col);
                        int eval = Minimax(depth + 1, true, maxDepth, alpha, beta);
                        UndoMove(col);

                        minEval = Math.Min(minEval, eval);
                        beta = Math.Min(beta, eval);

                        if (beta <= alpha) break; // Alpha-beta pruning
                    }
                }

                return minEval;
            }
        }

        static void UndoMove(int col)
        {
            // Find the lowest piece in this column and remove it
            for (int row = ROWS - 1; row >= 0; row--)
            {
                if (board[row, col] != EMPTY)
                {
                    board[row, col] = EMPTY;
                    return;
                }
            }
        }
    }
}
