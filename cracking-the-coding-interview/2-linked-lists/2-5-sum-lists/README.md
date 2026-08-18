# 2.5 Sum Lists

## Solution to task 1

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

The solution is pretty simple: just go simultaneously through the two lists and summ values, carrying 1 to the next sum if needed.

&nbsp;

## Solution to task 2

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

The task can be done similarly to the previous one, but first the input lists should be mirrored to avoid cumbersome carrying of 1. And second, the construction of the sum list should be done by inserting nodes to the head of the list.

