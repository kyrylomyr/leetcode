const find = (array, x) => {
  if (!array) {
    throw new Error("Array is null");
  }

  if (!x) {
    return null;
  }

  if (array.length === 0) {
    return -1;
  }

  let i = 1;
  while (i < array.length && array[i - 1] <= array[i]) {
    i++;
  }

  let from, to;
  if (i === array.length) {
    from = 0;
    to = array.length - 1;
  } else if (array[0] <= x && x <= array[i - 1]) {
    from = 0;
    to = i - 1;
  } else {
    from = i;
    to = array.length - 1;
  }

  let index = binarySearch(array, x, from, to);

  // Find the first occurrence of the duplicated items.
  while (index > 0 && array[index - 1] === array[index]) {
    index--;
  }

  return index;
};

const binarySearch = (array, x, from, to) => {
  if (array.length === 1) {
    return array[0] === x ? 0 : -1;
  }

  let mid;
  while (from <= to) {
    mid = (from + to) >> 1;
    if (x < array[mid]) {
      to = mid - 1;
    } else if (x > array[mid]) {
      from = mid + 1;
    } else {
      return mid;
    }
  }

  return -1;
};

exports.find = find;
