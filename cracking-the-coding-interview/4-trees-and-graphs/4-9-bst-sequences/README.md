# 4.9 BST Sequences

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N^2)     |
| Space | O(N^2)     |

&nbsp;

The solution is to combine BST with iterating through all combinations of the nodes from the left and right subtrees, where condition of sorted values is met. For example, if we have a root 5, and two subtrees [1, 2] and [3, 4], then all combinations would keep the same order of values:
* [5, 1, 2, 3, 4],
* [5, 1, 3, 2, 4],
* [5, 1, 3, 4, 2],
* [5, 3, 1, 2, 4],
* [5, 3, 1, 4, 2],
* [5, 3, 4, 1, 2].

5 is the prefix. 1 stays always before 2, and 3 stays always before 4.
