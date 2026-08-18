# 10.7 Missing Int

## Solution

|      | Complexity |
| ---- | ---------- |
| Time | O(N)       |

&nbsp;

Use a bit-vector to mark which integers are present in the file, and then find the first 0 bit that represents the missing integer.

### Follow-up task

Since the file contains distinct integers, we can split the number of integers into ranges and calculate how many integers are in each range during the first file read. Then read the file again with a similar logic as in the basic task, but only for the concrete range. The same approach can be repeated for the smaller size of memory: divide and then check the concrete ranges or divide into ranges again.
