# 6.1 The Heavy Pill

## Solution

The solution assumes that every bottle has up to `N` pills, where `N` - the number of bottles. So, in our case, the assumption is that each bottle has at least 20 pills.

Since we can measure the weigth of the pills only ones, let's take from the first bottle 1 pill, from the second bottle - 2 pills, 3rd - 3 pills, and so on. The number of taken pills is basically the bottle number.

The total number of pills taken for measurement in this case is
```
Nt = (1 + N) * N / 2
```

If the weight of a normal pill is `a`, then the total weight of N normal bottles (without heavy pills at all) would be
```
P = a * Nt
```

But in our case bottle `x` has heavy pills. Each heavy pill has a weight `b`. In this case the total weight with pills from one heavy bottle is
```
Q = a * Nt + (b - a) * x
```

where `(b - a)` is the difference in weight between a normal and a heavy pill.

The difference in total weight is
```
Q - P = a * Nt + (b - a) * x - a * Nt
Q - P = (b - a) * x
```

To find the bottle number `x` we use
```
x = (Q - P) / (b - a)
```

For our concrete case we know that
```
N = 20
Nt = (1 + 20) * 20 / 2 = 210
a = 1.0
P = 1.0 * 210 = 210.0
b = 1.1
b - a = 0.1
```

So, the final formula that gives us the bottle number is
```
x = (Q - 210.0) / 0.1
```

where Q - the result of the single measurement.

For example, if we have heavy pills in the bottle #3, then we would take 3 pills from it. The total weight would be `210.3`. The formula above gives us exactly bottle number 3:
```
x = (210.3 - 210.0) / 0.1 = 0.3 / 0.1 = 3
```
