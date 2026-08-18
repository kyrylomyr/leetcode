const sort = (items) => {
  console.log("To sort:", items);

  if (items && items.length > 1) {
    const temp = new Array(items.length);
    split(items, 0, items.length - 1, temp);
  }

  console.log("Sorted:", items);
};

const split = (items, from, to, temp) => {
  if (from < to) {
    console.log("Split from", from, "to", to, ":", items.slice(from, to + 1));

    const middle = ~~((from + to) / 2);

    split(items, from, middle, temp);
    split(items, middle + 1, to, temp);

    merge(items, from, middle, to, temp);
  }
};

const merge = (items, from, middle, to, temp) => {
  console.log("Merge:", items.slice(from, middle + 1), "and", items.slice(middle + 1, to + 1));

  for (let i = from; i <= to; i++) {
    temp[i] = items[i];
  }

  let left = from;
  let right = middle + 1;
  let current = left;

  while (left <= middle && right <= to) {
    if (temp[left] <= temp[right]) {
      items[current] = temp[left];
      left++;
    } else {
      items[current] = temp[right];
      right++;
    }
    current++;
  }

  while (left <= middle) {
    items[current] = temp[left];
    current++;
    left++;
  }

  console.log("Merged:", items.slice(from, to + 1));
};

exports.sort = sort;
