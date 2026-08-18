const { findMissingInt } = require("../missing-int.js");

test("searching in null file returns null", () => {
  const missing = findMissingInt(null);
  expect(missing).toBe(null);
});

test("searching in empty file returns null", () => {
  const missing = findMissingInt([]);
  expect(missing).toBe(null);
});

test("searching in file returns first missing integer", () => {
  const missing = findMissingInt([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 18, 20, 21]);
  expect(missing).toBe(17);
});
