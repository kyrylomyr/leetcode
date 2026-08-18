const { find } = require("../search-in-rotated-array.js");

test("searching in null array throws error", () => {
  const act = () => find(null, 7);
  expect(act).toThrowError();
});

test("searching in empty array returns -1", () => {
  const index = find([], 7);
  expect(index).toBe(-1);
});

test("searching for null in array returns null", () => {
  const index = find([1, 2, 3], null);
  expect(index).toBe(null);
});

test("searching existing item in rotated array returns its index", () => {
  const index = find([5, 7, 2, 3, 4], 7);
  expect(index).toBe(1);
});

test("searching non-existing item in rotated array returns -1", () => {
  const index = find([5, 7, 2, 3, 4], 6);
  expect(index).toBe(-1);
});

test("searching existing item in normal array returns its index", () => {
  const index = find([2, 3, 4, 5, 7, 9], 7);
  expect(index).toBe(4);
});

test("searching non-existing item in normal array returns -1", () => {
  const index = find([2, 3, 4, 5, 7, 9], 11);
  expect(index).toBe(-1);
});

test("searching existing item in array with single item returns 0", () => {
  const index = find([2], 2);
  expect(index).toBe(0);
});

test("searching non-existing item in array with single item returns -1", () => {
  const index = find([2], 5);
  expect(index).toBe(-1);
});

test("searching item in array with only duplicates returns 0", () => {
  const index = find([2, 2, 2], 2);
  expect(index).toBe(0);
});

test("searching item in array with duplicates returns first index", () => {
  const index = find([5, 2, 2, 2, 3, 4], 2);
  expect(index).toBe(1);
});
