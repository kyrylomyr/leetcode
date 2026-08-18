# 5.3 Flip Bit to Win

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

where N - number of bits in the input number

&nbsp;

The solution is to go through the bits of the number and count the length of the current and previous sequences to find the maximum if the bit is flipped in between them.
