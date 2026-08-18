# 1.1 Is Unique

## Solution 1

Do a bubble-like traversing array and compare for equality without swapping.

Doesn't use additional data structures.

## Solution 2

|       | Complexity |
| ----- | ---------- |
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

Simply use a hash set. Throw all characters into it 1 by 1 and then compare the lengths.

## Solution 3

|       | Complexity |
| ----- | ---------- |
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

Assume that **only 128 characters** might me used (ASCII table). Use **an additional boolean array** to indicate what characters were already met.
