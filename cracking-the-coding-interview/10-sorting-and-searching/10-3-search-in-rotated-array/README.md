# 10.3 Search in Rotated Array

## Solution

|       | Complexity |
| ----- | ---------- |
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

First, we find the "start" of the array: when the next item is bigger than the current one. Since it is rotated, this value is probably somewhere in the middle. Then we check which part of the array, before or after the found value, we should use for the usual binary search.
