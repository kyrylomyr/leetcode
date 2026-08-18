# 1.7 Rotate Matrix

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N^2)     |
| Space | O(1)       |

&nbsp;

For each cell we calculate the next 4 cells: the top-left value goes to the top-right cell, the top-right - to the bottom-right and so on. This way we don't need an extra matrix in memory.
