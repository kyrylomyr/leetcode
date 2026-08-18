const find = (array, x) => {
  if (!array) {
    throw new Error("Array is null");
  }

  if (!x) {
    return null;
  }

  const length = findLength(array, x);
  if (length === 0) {
    return -1;
  }

  if (length === 1) {
    return elementAt(array, 0) === x ? 0 : -1;
  }

  return binarySearch(array, x, 0, length);
};

// Predefined function by the task
const elementAt = (array, i) => {
  if (i < 0 || i >= array.length) {
    return -1;
  }

  return array[i];
};

const findLength = (array, x) => {
  if (elementAt(array, 0) === -1) {
    return 0;
  }

  if (elementAt(array, 1) === -1) {
    return 1;
  }

  let length = 2;
  while (true) {
    const item = elementAt(array, length - 1);
    if (item === -1 || item > x) {
      break;
    }
    length = length << 1;
  }

  return length;
};

const binarySearch = (array, x, from, to) => {
  let mid;
  while (from <= to) {
    mid = (from + to) >> 1;

    const midItem = elementAt(array, mid);
    if (midItem === -1 || x < midItem) {
      to = mid - 1;
    } else if (x > midItem) {
      from = mid + 1;
    } else {
      return mid;
    }
  }

  return -1;
};

exports.find = find;
