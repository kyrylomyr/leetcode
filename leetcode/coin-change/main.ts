function coinChange(coins: number[], amount: number): number {
  if (amount === 0) {
    return 0;
  }

  const n = new Array(amount + 1).fill(Number.MAX_VALUE);
  n[0] = 0;

  for (let i = 1; i <= amount; i++) {
    for (const coin of coins) {
      const left = i - coin;
      if (left >= 0) {
        n[i] = Math.min(n[i], n[left] + 1);
      }
    }
  }

  const solution = n[amount];
  return solution === Number.MAX_VALUE ? -1 : solution;
}

const input = { coins: [2, 5, 10, 1], amount: 27 };
console.log("Solution:", coinChange(input.coins, input.amount));
