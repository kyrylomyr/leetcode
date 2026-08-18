# 5.4 Next Number

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(1)       |
| Space | O(1)       |

&nbsp;

For getting the next closest number with the same number of 1-bits, the solution is the following: set the rightmost non-trailing 0-bit to 1, and then align the number of 1-bits to the right side of it. Similarly, we can get the previous closest number by setting the rightmost non-trailing 1-bit to 0 and then aligning the number of 1-bits to the right side of it.
