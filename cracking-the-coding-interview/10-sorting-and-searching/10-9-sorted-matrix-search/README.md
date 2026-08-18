# 10.9 Sorted Matrix Search

## Solution

|       | Complexity |
| ----- | ---------- |
| Time  | O(logMN)   |
| Space | O(1)       |

&nbsp;

The implementation of the idea from the book: search diagonal and split the matrix into rectangles.

The current implementation uses Binary Search to search each diagonal and splits the current rectangle into new ones by using the last points from the Binary Search.

The possible optimization could be done for the case when we search a single-dimensional rectangle: diagonals are not needed here.
