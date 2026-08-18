# 2.8 Loop Detection

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

The solution uses slow and fast pointers and consists of two steps. First, we run both pointers until they meet each other. It can happen if only the list contains a loop: at some moment, the fast pointer should make a loop and catch the slow one. After that, we reset the slow pointer to the list's head and run both pointers with the same speed until they met at the node that is the beginning of the loop.
