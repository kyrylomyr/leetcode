// Time: O(N) because of memoization
// Space: O(N)
function climbStairs(n: number): number {
  const mem: Record<number, number> = { 0: 1, 1: 1 };

  function climb(left: number): number {
    if (mem[left]) {
      return mem[left];
    }

    const opt1 = climb(left - 1);
    const opt2 = left > 1 ? climb(left - 2) : 0;

    const total = opt1 + opt2;
    mem[left] = total;

    return total;
  }

  return climb(n);
}
