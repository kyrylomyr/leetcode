# 6.9 100 Lockers

## Solution

In the beginning all doors are closed.

Door stays closed if it was opened and closed, opened and closed, and so on - toggled even number of times. And opposite, door will be left opened at end if it was toggled odd number of times.

On the first loop, man toggles every 1st door.

On the second loop - every 2nd door: 1, 2, 4, 6, 8...

On the third loop - every 3rd door: 1, 3, 6, 9, 12...

We can notice, that door is toggled if its number is evenly divisible by the loop number. It means, that in order to stay closed at the end it should have an even number of divisors.

So, the task is to find the number of divisors for the each door's number. If this value is even - door stays closed after 100th loop. If it is odd - door is opened.

Basically, we only need to know which numbers in a range from 1 to 100 have odd number of divisors.

Let's take a look at few examples:
* door 1 has a divisor 1 - odd number,
* door 4 has divisors 1, 2 and 4 - odd number,
* door 6 has divisors 1, 2, 3, 6 - even number,
* door 12 has divisors 1, 2, 3, 4, 6, 12 - even number,
* door 50 has divisors 1, 2, 5, 10, 25, 50 - even number,
* door 64 has divisors 1, 2, 4, 8, 16, 32, 64 - odd number.

Let's group them:
* door 1 divisors: (1 * 1),
* door 4 divisors: (1 * 4), (2 * 2),
* door 6 divisors: (1 * 6), (2 * 3),
* door 12 divisors: (1 * 12), (2 * 6), (3 * 4),
* door 50 divisors: (1 * 50), (2 * 25), (5 * 10),
* door 64 divisors: (1 * 64), (2 * 32), (4 * 16), (8 * 8).

We can notice that the odd number of divisors happens when one group has duplicate number. It is valid when the number has a square root.

So, the doors 1, 4, 9, 16, 25, 36, 49, 64, 81 and 100, or 10 doors will stay opened after 100 loops.
