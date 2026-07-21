function minCostClimbingStairs(cost: number[]): number {
  if (cost.length <= 1) {
    return 0;
  }

  const track = new Array(cost.length + 1);
  track[0] = 0;
  track[1] = 0;

  for (let i = 2; i < track.length; i++) {
    track[i] = Math.min(cost[i - 2] + track[i - 2], cost[i - 1] + track[i - 1]);
  }

  return track[track.length - 1];
}

const total = minCostClimbingStairs([1, 2, 3, 4, 5]);
console.info(total);
