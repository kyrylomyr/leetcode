# 4.7 Build Order

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(V+E)     |
| Space | O(V)       |

&nbsp;

The solution is to use DFS from the random project and on the recursive way back add projects to the end of the order list. On each step make sure to check if the project was already processed or was already seen in the current DFS to avoid loops. Repeat until all projects are added to the result list.
