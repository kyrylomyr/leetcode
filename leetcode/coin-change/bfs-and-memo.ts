import { Queue } from "datastructures-js";

function coinChange1(coins: number[], amount: number): number {
  type Node = { amount: number; coins: number };

  if (amount === 0) {
    return 0;
  }

  // Optimization: it doesn't make sense to continue with the amount we already had once again,
  // because every new such an amount will have higher number of coins.
  const set = new Set<number>([amount]);

  const queue = new Queue<Node>([{ amount, coins: 0 }]);
  while (queue.size() > 0) {
    const node = queue.dequeue()!;

    for (let i = 0; i < coins.length; i++) {
      const coin = coins[i];

      if (node.amount === coin) {
        return node.coins + 1;
      } else if (node.amount > coin) {
        const newAmount = node.amount - coin;

        if (!set.has(newAmount)) {
          queue.enqueue({ amount: newAmount, coins: node.coins + 1 });
          set.add(newAmount);
        }
      }
    }
  }

  return -1;
}

const input = { coins: [1, 2, 5], amount: 100 };
console.log("Solution:", coinChange1(input.coins, input.amount));
