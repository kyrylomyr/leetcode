# 3.1 Three in One

## Solution

|               | Complexity |
|---------------|------------|
| Time for Push | O(N)       |
| Time for Pop  | O(1)       |
| Time for Peek | O(1)       |
| Space         | O(N)       |

&nbsp;

The `ArrayMultiStack` has a straightforward implementation. The whole internal array consists of N parts - one for each stack. For each one, we manage the index of the head and tail. Having them helps with adding and removing items. The only difficulty is extending the array when the stack is out of space. Initially, every stack has an equal portion of free array cells. When one has an overflow, we double only its size. All other array items are shifted right.

Pros and cons of the current implementation:
* It is simple.
* Space extension only for the single stack.
* Wasted space for empty stacks.

Possible improvements:
* Reuse space of the empty stacks.
* Loop index of the tail over the array end.
