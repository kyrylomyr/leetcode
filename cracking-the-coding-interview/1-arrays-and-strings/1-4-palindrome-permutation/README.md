# 1.4 Palindrome Permutation

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

Assume that **only 128 characters** might me used (ASCII table). Use **an additional int array** to +1 each character from the string. Skip spaces. The number of odd characters must be 1 if the string has an odd length. Otherwise, all characters must have the even number.
