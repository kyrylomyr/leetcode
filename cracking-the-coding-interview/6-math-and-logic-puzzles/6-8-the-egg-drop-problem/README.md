# 6.8 The Egg Drop Problem

## Solution

The important condition to understand is that we have an abstract egg that can be dropped multiple times. It is meant that if the `N = 20`, then we can safely drop the egg from the floors 1 to 19 and it is still will be intact.

The first easiest and not optimal solution is to use only one egg and start dropping it from floor 1, then - from floor 2, 3, 4, and so on until it breaks. In the best scenario, we need only 1 drop, in the worst - 100.

Since we have 2 eggs, we can increase the "step" of the first egg. For example, drop it from the floor 20, then - from the 40, 60, 80, and 100. If it breaks on the 80th floor, then we can use the second egg to traverse floors from 60 to 80 with step 1. It is a bit similar to binary search, but we have only 2 eggs, so the step for the second one must be always 1 and the search will be linear in the second case.

The question is what step `S` to take for the first egg.

If it breaks on the floor 20, then in the worst case we do 20 drops (1 drop of the first egg, and 19 - of the second).

If it breaks on the floor 100, then the worst case is 24 drops (5 drops of the first egg, and 19 - of the second).

Ideally would be to change step `S` so the sum of the drops in the worst-case stays the same. By decreasing the step for each next drop, we decrease the needed number of drops of the second egg. Since the step for the second egg is always 1, then we need to decrease `S` also by 1 before each drop.

This can be expressed as an equation (`S` can be `1..100`):
```
S + (S - 1) + (S - 2) + (S - 3) + ... + 1 = 100
```

This is basically an arithmetic progression with `N = S`:
```
S (S + 1) / 2 = 100
S = 13.651 = ~14
```

So, we need to drop the egg from the floors 14, 27, 39, 50, 60, 69, 77, 84, 90, 95, and 100.

Only in the case of floor 100, the sum will be less than 14.
