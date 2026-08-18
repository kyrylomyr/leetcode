# 4.12 Paths with Sum

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(logN)    |

&nbsp;

The solution is to traverse the tree using DFS, and on each node collect the current sum of the values. Then, on every node it is possible to lookup the sums which are different from the current exactly by the target sum.
