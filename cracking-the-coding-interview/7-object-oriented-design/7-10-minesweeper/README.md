# 7.10 Minesweeper

## Solution

To implement the game we need the following classes:

- Class `Cell` holds information if the cell has a bomb or not, whether it is open or has a flag.
- Class `Board` implements the board, and counts how many bombs and closed cells are left.
- Class `Game` maintains the game status, initializes a new game, and updates the game state after each turn.
- Class `Display` is supposed to render the board state on the screen.
