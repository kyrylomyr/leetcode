const find = (array, x) => {
  if (!array) {
    throw new Error("Array is null");
  }

  if (x === null || x === undefined) {
    return null;
  }

  if (array.length === 0) {
    return -1;
  }

  if (array.length === 1) {
    return array[0] === x ? 0 : -1;
  }

  return binarySearch(array, x, 0, array.length - 1);
};

const binarySearch = (array, x, from, to) => {
  let mid;
  while (from <= to) {
    mid = (from + to) >> 1;
    if (array[mid] === x) {
      return mid;
    }

    if (array[mid] === "") {
      mid = findClosestNonEmptyString(array, mid, from, to);
      if (mid === -1) {
        return -1;
      }
    }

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

const findClosestNonEmptyString = (array, i, from, to) => {
  let left = i - 1;
  let right = i + 1;
  while (true) {
    if (left < from && right > to) {
      return -1;
    }

    if (left >= from && array[left] !== "") {
      return left;
    }

    if (right <= to && array[right] !== "") {
      return right;
    }

    left--;
    right++;
  }
};

exports.find = find;
