// O(N)
function minSubArrayLen(target: number, nums: number[]): number {
  let answer = nums.length + 1;

  let i = 0;
  let j = 0;
  let sum = 0;

  while (j < nums.length) {
    sum += nums[j++];

    while (sum >= target) {
      const len = j - i;
      if (len < answer) {
        answer = len;
      }

      sum -= nums[i++];
    }
  }

  return answer > nums.length ? 0 : answer;
}
