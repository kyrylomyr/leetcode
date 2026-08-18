# 4.6 Successor

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

Since there is a link to the parent node, the task is just about to handle a few cases of traversing up. The "in-order" means that the left subtree is traversed first, then comes the current node, and then - the right subtree. So, the algorithm should correctly determine from which subtree we come up, and what would be the next one.
