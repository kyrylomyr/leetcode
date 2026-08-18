const { sort } = require("./quick-sort.js");

test("sorting empty array changes nothing", () => {
  const items = [];
  sort(items);
  expect(items.length).toBe(0);
});

test("sorting sorted items changes nothing", () => {
  const items = [3, 5, 10, 17];
  sort(items);
  expect(items).toEqual([3, 5, 10, 17]);
});

test("sorting odd number of items works as expected", () => {
  const items = [17, 3, 10, 5, 1];
  sort(items);
  expect(items).toEqual([1, 3, 5, 10, 17]);
});

test("sorting even number of items works as expected", () => {
  const items = [17, 3, 10, 5];
  sort(items);
  expect(items).toEqual([3, 5, 10, 17]);
});

test("sorting with duplicates works as expected", () => {
  const items = [17, 3, 3, 10, 5, 5];
  sort(items);
  expect(items).toEqual([3, 3, 5, 5, 10, 17]);
});
