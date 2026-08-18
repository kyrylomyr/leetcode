const sort = (items) => {
  console.log("To sort:", items);

  if (items && items.length > 1) {
    sortPartition(items, 0, items.length - 1);
  }

  console.log("Sorted:", items);
};

const sortPartition = (items, from, to) => {
  const partitionIndex = partition(items, from, to);
  if (from < partitionIndex - 1) {
    sortPartition(items, from, partitionIndex - 1);
  }
  if (partitionIndex < to) {
    sortPartition(items, partitionIndex, to);
  }
};

const partition = (items, from, to) => {
  console.log("To partition:", items.slice(from, to + 1));

  const middle = ~~((from + to) / 2);
  const pivot = items[middle];
  console.log("Pivot value at", middle, "is", pivot);

  let left = from;
  let right = to;
  while (left <= right) {
    while (items[left] < pivot) {
      left++;
    }

    while (items[right] > pivot) {
      right--;
    }

    if (left <= right) {
      swap(items, left, right);
      left++;
      right--;
    }
  }

  console.log("Partitioned:", items.slice(from, to + 1));
  return left;
};

const swap = (items, i, j) => {
  const temp = items[i];
  items[i] = items[j];
  items[j] = temp;
};

exports.sort = sort;
