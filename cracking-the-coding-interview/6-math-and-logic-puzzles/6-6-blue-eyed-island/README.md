# 6.6 Blue-Eyed Island

## Solution

Initial conditions:
* People don't know their own color of eyes.
* There are no mirrors on the island.
* People don't tell each other their eye color.
* Each person takes a look at all other people every day.
* There is at least 1 person with blue eyes.
* People are smart :)
* There are `N` people and `B` blue-eyed ones. `N >= 1`, `B >= 1`.

If `N = 1` then it is simple: the only person has blue eyes and he should fly on the first evening.

If `N > 1` then we need to check a few cases.

If `B = 1`, then a person with blue eyes will see that there are no other people with blue eyes on the first day. That means, that he is the only one who has blue eyes. Thus, he should fly on the first evening. To summarise:
```
B = 1, X = 1
```
where X - number of nights required to transfer all blue-eyed people.

If `B = 2`, then each blue-eyed person will find exactly 1 blue-eyed person on day 1. Each one still doesn't know his eye color. So, on the first evening, both of them stay. On day 2 they see each other again. But this time they understand, that if `B = 1` then the only person with blue eyes would already fly away last evening. But they still find an exactly 1 blue-eyed person. So, their own eye color should also be blue. As a result, both (2) blue-eyed people should fly on the evening of the day 2:
```
B = 2, X = 2
```

If we apply the same logic to day `K`, we see that `K` people will fly on day `K`.

It means that to transfer `B` people with blue eyes we need `B` days.
