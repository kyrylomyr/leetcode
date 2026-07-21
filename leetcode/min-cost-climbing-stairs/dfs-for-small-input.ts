function minCostClimbingStairs1(cost: number[]): number {
  if (cost.length <= 1) {
    return 0;
  }

  let min = Number.MAX_VALUE;
  const set = new Set<number>([]);

  function climb(i: number, sum: number) {
    if (i >= cost.length - 2) {
      if (sum < min) {
        min = sum;
      }

      return;
    }

    if (set.has(i)) {
      return;
    }

    climb(i + 1, sum + cost[i + 1]);
    climb(i + 2, sum + cost[i + 2]);
  }

  climb(-1, 0);

  return min;
}

const total = minCostClimbingStairs1([1, 2, 3, 4, 5]);
console.info(total);
