# 6.4 Ants on a Triangle

## Solution

We have a shape with `n` vertices. Each ant on each vertex can move in two directions: left or right. Therefore we have `2^n` different cases of how they can move.

Collision doesn't happen if only all ants move in the same direction. There are only two cases for this: when all of them move left or right. So, the collision happens in `2^n - 2` cases. Thus, the probability of a collision is
```
P = (2^n - 2) / 2^n = 1 - 1 / 2^(n - 1)
```

For the initial case of triangle we have a probability:
```
P(3) = 1 - 1 / 2^2 = 0.75
```
