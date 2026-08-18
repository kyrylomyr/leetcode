# 1.9 String Rotation

## Solution

|       | Complexity |
|-------|------------|
| Time  | O(N)       |
| Space | O(1)       |

&nbsp;

Rotation is basically splitting the original string into two parts (say, A and B) and swapping them. So, the original string AB becomes BA. When we have a rotation, the `isSubstring(BA, ABAB)` will return `true`.

Now, to check that the S2 is the rotation of the S1, we can use the provided `isSubstring()` just once to check that S2 is substring of S1S1.
