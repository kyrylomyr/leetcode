# 1.8 Zero Matrix

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(MN)      |
| Space | O(M+N)     |

&nbsp;

Need to remember only rows and columns which should be set to zero, no need to remember concrete cells. For this, two additional hash sets are used.
