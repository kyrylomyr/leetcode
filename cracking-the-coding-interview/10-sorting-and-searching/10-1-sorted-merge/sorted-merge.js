const merge = (a, b) => {
  if (!a) {
    throw new Error("A is null");
  }

  if (!b || b.length === 0) {
    return a;
  }

  const aCount = a.indexOf(null);
  const bCount = b.length;

  if (aCount === -1 || a.length - aCount < bCount) {
    throw new Error("A is too small to fit B");
  }

  let indexA = aCount - 1;
  let indexB = bCount - 1;
  let current = indexA + bCount;

  while (indexB >= 0) {
    if (a[indexA] > b[indexB]) {
      a[current] = a[indexA];
      indexA--;
    } else {
      a[current] = b[indexB];
      indexB--;
    }
    current--;
  }

  return a;
};

exports.merge = merge;
