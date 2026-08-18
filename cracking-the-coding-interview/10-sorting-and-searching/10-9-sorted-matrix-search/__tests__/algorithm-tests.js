const { Matrix, Point, find } = require("../sorted-matrix-search.js");

test("searching in null matrix returns null", () => {
  const result = find(null, 57);
  expect(result).toBe(null);
});

test("searching in empty matrix returns null", () => {
  const matrix = new Matrix([[]]);
  const result = find(matrix, 55);
  expect(result).toBe(null);
});

test("searching for null in matrix returns null", () => {
  const matrix = new Matrix([
    [15, 20, 40, 85],
    [20, 35, 60, 95],
    [30, 55, 95, 105],
    [40, 80, 100, 120]
  ]);
  const result = find(matrix, null);
  expect(result).toBe(null);
});

test("searching existing number in square matrix returns its coordinates", () => {
  const matrix = new Matrix([
    [15, 20, 40, 85],
    [20, 35, 60, 95],
    [30, 55, 95, 105],
    [40, 80, 100, 120]
  ]);
  const result = find(matrix, 55);
  expect(result).toEqual(new Point(2, 1));
});

test("searching existing number on the main diagonal returns its coordinates", () => {
  const matrix = new Matrix([
    [15, 20, 40, 85],
    [20, 35, 60, 95],
    [30, 55, 95, 105],
    [40, 80, 100, 120]
  ]);
  const result = find(matrix, 95);
  expect(result).toEqual(new Point(2, 2));
});

test("searching non-existing number in square matrix returns [-1, -1]", () => {
  const matrix = new Matrix([
    [15, 20, 40, 85],
    [20, 35, 60, 95],
    [30, 55, 95, 105],
    [40, 80, 100, 120]
  ]);
  const result = find(matrix, 57);
  expect(result).toEqual(new Point(-1, -1));
});

test("searching existing number in rectangle matrix returns its coordinates", () => {
  const matrix = new Matrix([
    [15, 20, 40],
    [20, 35, 60],
    [30, 55, 95],
    [40, 80, 100]
  ]);
  const result = find(matrix, 55);
  expect(result).toEqual(new Point(2, 1));
});

test("searching non-existing number in rectangle matrix returns [-1, -1]", () => {
  const matrix = new Matrix([
    [15, 20, 40],
    [20, 35, 60],
    [30, 55, 95],
    [40, 80, 100]
  ]);
  const result = find(matrix, 57);
  expect(result).toEqual(new Point(-1, -1));
});

test("searching existing number in matrix with single item returns [0, 0]", () => {
  const matrix = new Matrix([[15]]);
  const result = find(matrix, 15);
  expect(result).toEqual(new Point(0, 0));
});

test("searching non-existing number in matrix with single item returns [0, 0]", () => {
  const matrix = new Matrix([[50]]);
  const result = find(matrix, 15);
  expect(result).toEqual(new Point(-1, -1));
});
