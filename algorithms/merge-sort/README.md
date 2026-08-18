# Merge Sort

|       | Complexity |
| ----- | ---------- |
| Time  | O(N logN)  |
| Space | O(N)       |

&nbsp;

The algorithm implementation uses a `temp` array created once for all operations to avoid extra operations of the memory allocation.

The last step in the merge is to copy the remaining items. We copy only items from the left part because the right part is already in place.
