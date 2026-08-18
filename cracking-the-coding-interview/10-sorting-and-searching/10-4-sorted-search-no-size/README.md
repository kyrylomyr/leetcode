# 10.4 Sorted Search, No Size

## Solution

|       | Complexity |
| ----- | ---------- |
| Time  | O(logN)    |
| Space | O(1)       |

&nbsp;

The implementation of the `find(x)` method consists of two steps:

- find the length by checking elements using `elementAt(i)` method and increasing it `x2` until `-1` is returned;
- using Binary Search algorithm.
