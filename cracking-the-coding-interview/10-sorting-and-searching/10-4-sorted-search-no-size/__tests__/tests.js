const { find } = require("../sorted-search-no-size.js");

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

test("searching existing item returns its index", () => {
  const index = find([2, 3, 4, 7, 9, 12, 18, 22], 7);
  expect(index).toBe(3);
});

test("searching non-existing item returns -1", () => {
  const index = find([2, 3, 4, 7, 9, 12, 18, 22], 6);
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

test("searching item in array with only duplicates returns any index", () => {
  const index = find([2, 2, 2], 2);
  expect([0, 1, 2]).toContain(index);
});

test("searching item in array with duplicates returns index of any of them", () => {
  const index = find([2, 3, 4, 4, 4, 12, 18, 22], 4);
  expect([2, 3, 4]).toContain(index);
});
