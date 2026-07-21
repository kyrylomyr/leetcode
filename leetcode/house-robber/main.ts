function rob(nums: number[]): number {
  if (nums.length === 0) {
    return 0;
  }

  if (nums.length === 1) {
    return nums[0];
  }

  const sum = new Array<number>(nums.length + 3);
  sum[0] = 0;
  sum[1] = 0;
  sum[2] = 0;

  for (let i = 0; i < nums.length; i++) {
    sum[i + 3] = Math.max(sum[i] + nums[i], sum[i + 1] + nums[i]);
  }

  return Math.max(sum[sum.length - 1], sum[sum.length - 2]);
}

const answer = rob([3, 1, 1, 5, 1, 1, 7]);
console.info(answer);
