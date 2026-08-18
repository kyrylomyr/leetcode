# 10.8 Find Duplicates

## Solution

|      | Complexity |
| ---- | ---------- |
| Time | O(N)       |

&nbsp;

Use a bit-vector to mark which integers are present and start printing duplicates when we find an already marked integer. 4KB should be enough to fit bits for 32000 distinct integers.
