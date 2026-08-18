# 7.6 Jigsaw

## Solution

The solution can be implemented using the following classes:

- Class `Piece` represents the puzzle piece with 4 edges.
- Each edge is implemented using the class `Edge` and has one of the 3 `EdgeType`s: flat, in or out.
- Class `Puzzle` holds the board for allocating pieces, the list of unallocated pieces and solves the puzzle.
