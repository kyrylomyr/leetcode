# 5.6 Conversion

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(1)       |
| Space | O(1)       |

&nbsp;

The difference between the two numbers can be found by applying `XOR` operation. The number of 1-bits in the result is the number of bits that must be flipped to convert one number into another. To calculate the number of 1-bits in the result, we can use the following trick: `x = x & (x - 1)` until the `x` is 0 and count the number of steps.
