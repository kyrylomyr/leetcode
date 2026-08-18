const find = (items, item) => {
  if (!items) {
    return null;
  }

  if (items.length === 0) {
    return -1;
  }

  if (items.length === 1) {
    return items[0] === item ? 0 : -1;
  }

  let from = 0;
  let to = items.length - 1;
  let mid;

  while (from <= to) {
    mid = (from + to) >> 1;
    if (item < items[mid]) {
      to = mid - 1;
    } else if (item > items[mid]) {
      from = mid + 1;
    } else {
      return mid;
    }
  }

  return -1;
};

exports.find = find;
