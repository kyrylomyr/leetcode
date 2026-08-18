# 6.3 Dominos

## Solution

Assume, that it doesn't matter what is on the particular domino. The only important fact is that each one takes exactly 2 cells on the board.

The chessboard has 64 cells, so it can be covered completely by the 32 dominos. In our case, two diagonally-opposite cells are removed. So, there are 62 cells, and, in theory, 31 dominos should be enough to cover them.

The tricky part is the following: due to the nature of the chessboard, each domino can be placed exactly on one white and one black cell. Because we removed two diagonal cells, we have either 30 white and 32 black cells, or 32 white and 30 black cells. From this, we can deduce that we can't create 31 black-white cell pairs.

So, it is not possible to cover such a board using 31 dominos.
