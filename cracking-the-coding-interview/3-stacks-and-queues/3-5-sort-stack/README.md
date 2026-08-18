# 3.5 Sort Stack

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N^2)     |
| Space | O(N)       |

&nbsp;

The solution uses an additional temporary stack. We pop items from the input stack one by one and then find the place for them in the temporary stack. At the end we return all items to the initial stack.
