// O(N)
function minSubArrayLen1(target: number, nums: number[]): number {
  let answer = nums.length + 1;

  let i = 0;
  let j = 0;
  let sum = 0;

  function tryUpdateAnswer() {
    const len = j - i;
    if (len < answer) {
      answer = len;
    }
  }

  while (j < nums.length) {
    while (j < nums.length) {
      sum += nums[j];
      j++;

      if (sum >= target) {
        tryUpdateAnswer();
        break;
      }
    }

    while (i < j) {
      sum -= nums[i];
      i++;

      if (sum >= target) {
        tryUpdateAnswer();
      } else {
        break;
      }
    }
  }

  return answer > nums.length ? 0 : answer;
}
