const { reorder } = require("../peaks-and-valleys.js");

test("reordering null array of numbers returns null", () => {
  const result = reorder(null);
  expect(result).toBe(null);
});

test("reordering empty array of numbers returns empty array", () => {
  const result = reorder([]);
  expect(result).toEqual([]);
});

test("reordering array of a single number returns this array as is", () => {
  const result = reorder([17]);
  expect(result).toEqual([17]);
});

test("reordering array of a two numbers returns this array as is", () => {
  const result = reorder([17, 7]);
  expect(result).toEqual([17, 7]);
});

test.each([
  [
    [5, 3, 1, 2, 3],
    [5, 1, 3, 2, 3]
  ],
  [
    [9, 1, 0, 4, 8, 7],
    [9, 0, 8, 1, 7, 4]
  ]
])("reordering %p returns %p", (numbers, expected) => {
  const result = reorder(numbers);
  expect(result).toEqual(expected);
});
