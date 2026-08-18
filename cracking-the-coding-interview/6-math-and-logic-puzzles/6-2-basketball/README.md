# 6.2 Basketball

## Solution

The probability of winning the game 1 is
```
P1 = p
```

The player wins the game 2 if he makes 2 or 3 successfull shots. In this case the probability of winning the game 2 is
```
P2 = P22 + P23
```

The probability of the successfull shot is `p`. Thus, the probability of the failed shot is `(1 - p)`. That means
```
P23 = p * p * p = p^3
P22 = p * p * (1 - p) + p * (1 - p) * p + (1 - p) * p * p = 3 * p^2 * (1 - p)
P2 = p^3 + 3 * p^2 * (1 - p) = p^3 + 3 * p^2 - 3 * p^3 = 3 * p^2 - 2 * p^3
```

It makes sense to play choose game 1 when `P1 > P2`.
```
P1 > P2
p > 3 * p^2 - 2 * p^3
1 > 3 * p - 2 * p^2
2 * p^2 - 3 * p + 1 > 0
```

Let's solve it:
```
2 * p^2 - 3 * p + 1 = 0
D = (-3)^2 - 4 * 2 * 1 = 1
p1 = (3 + sqrt(1)) / 4 = 1
p2 = (3 - sqrt(1)) / 4 = 0.5

--- + --- 0.5 --- - --- 1 --- + ---
p < 0.5 and p > 1
```

We know that `p <= 0` by definition. That means that it makes sense to play game 1 when `p < 0.5`.
