# 10.2 Group Anagrams

## Solution

|       | Complexity |
| ----- | ---------- |
| Time  | O(N logN)  |
| Space | O(N)       |

&nbsp;

The solution looks like a Bucket Sort: take each word, and sort its characters to get a key that is then used to group the words in a hash table. Then go through the keys and flatten the hash table to the array.
