# 2.2 Return Kth to Last

## Solution 1

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

The most straightforward solution: go through the list to count the number of nodes. Then start again from the head and find the node with index `N-k`.

## Solution 2

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(N)       |

&nbsp;

Go through the list in recursion. When reached the end, start counting from the end. Return either the current node if the index is less than `k`, or return the node returned by the next function call.

## Solution 1

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

The most elegant solution. Use two pointers to nodes. They both starts from the head. Move only one pointer until the distance between them is `k`. Then move both until the end of the list keeping the distance.
