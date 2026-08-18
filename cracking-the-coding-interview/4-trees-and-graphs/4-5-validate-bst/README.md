# 4.5 Validate BST

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(logN)    |

&nbsp;

The task is solved by traversing nodes using DFS and checking the definition of the BST for each node: `any left value < current value <= any right value`. In the implemented algorithm the left and right value is updated on each step.
