# 6.7 The Apocalypse

## Solution

`B` - boys, `G` - girls.

The probability of having a girl as a first child is:
```
P(G) = 0.5
```

The probability of having a girl as a second child is:
```
P(1BG) = 0.25
```
`BG` means that the first child was a boy, and the second - was a girl.

If we continue, we get the following:
```
P(2BG) = 0.125
P(3BG) = 0.0625
P(4BG) = 0.0313
P(5BG) = 0.0156
P(6BG) = 0.0078 - less than 1%
```

The expected average number of boys per family can be calculated as
```
Nb = 0.5 * 0 +
     0.25 * 1 +
     0.125 * 2 +
     0.0625 * 3 +
     0.0313 * 4 +
     0.0156 * 5 +
     0.0078 * 6 = 0.94
```

If we take a large number of boys in the list above, we get:

![Formula](formula.png)

That means, in each family on average will be 1 girl and 1 boy, and the resulting gender relation is 1:1.
