const { Rectangle, Point, getDiagonal, getMiddlePoint } = require("../sorted-matrix-search.js");

test("getting diagonal in whole matrix's square returns its points", () => {
  const rect = new Rectangle(new Point(0, 0), new Point(3, 3));
  const [topLeftPoint, bottomRightPoint] = getDiagonal(rect);
  expect(topLeftPoint).toEqual(new Point(0, 0));
  expect(bottomRightPoint).toEqual(new Point(3, 3));
});

test("getting diagonal in square returns its points", () => {
  const rect = new Rectangle(new Point(2, 0), new Point(3, 1));
  const [topLeftPoint, bottomRightPoint] = getDiagonal(rect);
  expect(topLeftPoint).toEqual(new Point(2, 0));
  expect(bottomRightPoint).toEqual(new Point(3, 1));
});

test("getting diagonal in horizontal rectangle returns its points", () => {
  const rect = new Rectangle(new Point(1, 1), new Point(2, 5));
  const [topLeftPoint, bottomRightPoint] = getDiagonal(rect);
  expect(topLeftPoint).toEqual(new Point(1, 1));
  expect(bottomRightPoint).toEqual(new Point(2, 2));
});

test("getting diagonal in horizontal single-line rectangle returns its points", () => {
  const rect = new Rectangle(new Point(1, 1), new Point(1, 5));
  const [topLeftPoint, bottomRightPoint] = getDiagonal(rect);
  expect(topLeftPoint).toEqual(new Point(1, 1));
  expect(bottomRightPoint).toEqual(new Point(1, 1));
});

test("getting diagonal in vertical single-line rectangle returns its points", () => {
  const rect = new Rectangle(new Point(1, 1), new Point(5, 1));
  const [topLeftPoint, bottomRightPoint] = getDiagonal(rect);
  expect(topLeftPoint).toEqual(new Point(1, 1));
  expect(bottomRightPoint).toEqual(new Point(1, 1));
});

test("getting middle point in diagonal with odd number of points returns its row and column", () => {
  const midPoint = getMiddlePoint(new Point(1, 1), new Point(5, 5));
  expect(midPoint).toEqual(new Point(3, 3));
});

test("getting middle point in diagonal with even number of points returns its row and column", () => {
  const midPoint = getMiddlePoint(new Point(1, 1), new Point(4, 4));
  expect(midPoint).toEqual(new Point(2, 2));
});

test("getting middle point in diagonal with single point returns this point", () => {
  const midPoint = getMiddlePoint(new Point(2, 2), new Point(2, 2));
  expect(midPoint).toEqual(new Point(2, 2));
});
