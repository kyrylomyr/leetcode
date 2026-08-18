# 2.1 Remove Dups

## Solution 1

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(N)       |

&nbsp;

A hash set is used to track what items were already met during the looping through linked list nodes.

## Solution 2

|       | Complexity |
|-------|------------|
| Time  | O(N^2)     |
| Space | O(1)       |

&nbsp;

Use two markers: the first one goes through the list, the second one starts after the first one to compare each item with each. Something similar to bubble sort. This approach doesn't consume additional space for the hash set.
