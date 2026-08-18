# 6.10 Poison

## Solution

A possible solution is to divide the bottles into groups each week. One group for each available (not positive) test strip.

So, on the week 1 we group by 100 bottles. By the end of the week we know in which group there is a poison.

On the week 2 we use groups of `100 / 9 = 12` bottles per 9 left strips.

On the week 3 we use groups of `12 / 8 = 2` bottles per 8 left strips.

On the last week 4 we check both bottles.

So, we need 4 weeks or 28 days to find the bottle with poison.
