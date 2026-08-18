# 4.8 First Common Ancestor

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

The solution is to use DFS: if one node is found on the left subtree, and another one - on the right subtree, then the current node is the common ancestor.
