# 10.5 Sparse Search

## Solution

|              | Complexity |
| ------------ | ---------- |
| Time (best)  | O(logN)    |
| Time (worst) | O(N)       |
| Space        | O(1)       |

&nbsp;

To solve the task it makes sense to use a slightly modified Binary Search algorithm. When we calculate a middle point, if the value at this index is an empty string, then we need to find the closest non-empty string.

An empty string is a valid string to search.
