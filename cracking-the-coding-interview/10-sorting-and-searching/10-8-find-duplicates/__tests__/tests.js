const { findDuplicates } = require("../find-duplicates.js");

test("searching in null array of integers returns null", () => {
  const duplicates = findDuplicates(null);
  expect(duplicates).toBe(null);
});

test("searching in empty array of integers returns empty array", () => {
  const duplicates = findDuplicates([]);
  expect(duplicates).toEqual([]);
});

test("searching in array with duplicates returns duplicates", () => {
  const duplicates = findDuplicates([1, 2, 2, 2, 4, 5, 7, 7, 8, 9, 10, 25, 25, 26, 27, 31756, 31678, 31678, 31900]);
  expect(duplicates).toEqual([2, 2, 7, 25, 31678]);
});
