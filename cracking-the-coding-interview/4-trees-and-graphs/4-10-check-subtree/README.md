# 4.10 Check Subtree

## Solution

|       | Complexity        |
|-------|-------------------|
| Time  | O(NM)             |
| Space | O(logN) + O(logM) |

&nbsp;

The solution is to traverse the main tree until the root of the second tree is found. And from that node traverse both trees to check if they have the same nodes.
