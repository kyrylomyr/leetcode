# 5.1 Insertion

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(1)       |
| Space | O(1)       |

&nbsp;

First, make the "hole" in the `N` using the mask that looks like `1111000001111` where the number of `0` and it's location depends on values of `i` and `j`. Then, do a logical `OR` with `M` shifted right by `i`.
