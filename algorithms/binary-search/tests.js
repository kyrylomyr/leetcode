const { find } = require("./binary-search.js");

test("searching in null array returns null", () => {
  const index = find(null, 1);
  expect(index).toBe(null);
});

test("searching in empty array returns negative index", () => {
  const index = find([], 1);
  expect(index).toBe(-1);
});

test("searching in array with even number of items returns expected index", () => {
  const index = find([1, 5, 7, 10], 5);
  expect(index).toBe(1);
});

test("searching in array with odd number of items returns expected index", () => {
  const index = find([1, 5, 7, 10, 17], 17);
  expect(index).toBe(4);
});

test("searching for a non-existing item returns negative index", () => {
  const index = find([1, 5, 7, 10], 3);
  expect(index).toBe(-1);
});
