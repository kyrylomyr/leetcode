# 2.6 Palindrome

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

The simplest implementation is to use a stack and two pointers: fast and slow. Pointers are used to find the middle of the list while pushing the first part of it into stack. Then, slow pointer moves through the second part of the list, pops stored nodes from the stack and compares them with the current one.
