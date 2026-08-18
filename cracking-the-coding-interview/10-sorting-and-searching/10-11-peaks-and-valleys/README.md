# 10.11 Peaks and Valleys

## Solution

|       | Complexity |
| ----- | ---------- |
| Time  | O(N logN)  |
| Space | O(N)       |

&nbsp;

First, we sort the array normally. Then we create a new array by picking items from the beginning and the end of the sorted array. This way we "mix" small and big numbers.
