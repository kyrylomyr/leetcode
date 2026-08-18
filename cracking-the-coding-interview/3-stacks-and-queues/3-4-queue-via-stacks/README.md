# 3.4 Queue via Stacks

## Solution

|                  | Complexity |
|------------------|------------|
| Time for Enqueue | O(1)       |
| Time for Dequeue | O(N)       |
| Space            | O(N)       |

&nbsp;

The queue implementation uses two stacks (front and back) according to the task. The front stack receives all enqueued items. To simulate the queue behavior we move items from the front stack to the back stack. During this process, we naturally inverse the order of items. Dequeue operation is done by popping items from the back stack.
