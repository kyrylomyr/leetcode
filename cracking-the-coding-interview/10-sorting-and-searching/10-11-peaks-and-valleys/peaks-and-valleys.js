const reorder = (numbers) => {
  if (!numbers || numbers.length <= 2) {
    return numbers;
  }

  const sorted = numbers.sort((a, b) => b - a);

  const result = [];
  let high = 0;
  let low = numbers.length - 1;
  while (true) {
    result.push(sorted[high++]);
    if (high > low) {
      break;
    }

    result.push(sorted[low--]);
    if (low < high) {
      break;
    }
  }

  return result;
};

exports.reorder = reorder;
