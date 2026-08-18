# 3.2 Stack Min

## Solution

|               | Complexity |
|---------------|------------|
| Time for Push | O(1)       |
| Time for Pop  | O(1)       |
| Time for Peek | O(1)       |
| Time for Min  | O(1)       |
| Space         | O(N)       |

&nbsp;

The idea behind the solution is to keep items in one stack and track the min values in a separate one. When a new item is pushed, we add its value to the second stack if it is less or equal to the already stored.
