# 3.3 Stack of Plates

## Solution

|                | Complexity |
|----------------|------------|
| Time for Push  | O(1)       |
| Time for Pop   | O(1)       |
| Time for PopAt | O(1)       |
| Space          | O(N)       |

&nbsp;

The implementation uses an internal list of stacks. Whenever the last stack in the list reaches its maximum capacity, the new stack is created. Empty stacks are removed from the list automatically. There could be a situation when multiple stacks exist internally, and some of them are not full.
