const { merge } = require("../sorted-merge.js");

test("merging null arrays throws error", () => {
  const act = () => merge(null, null);
  expect(act).toThrowError();
});

test("merging null array A and non-empty array B throws error", () => {
  const act = () => merge(null, [1, 3, 5]);
  expect(act).toThrowError();
});

test("merging non-empty array A and null array B returns A", () => {
  const result = merge([1, 3, 5], null);
  expect(result).toEqual([1, 3, 5]);
});

test("merging non-empty array A and empty array B returns A", () => {
  const result = merge([1, 3, 5], []);
  expect(result).toEqual([1, 3, 5]);
});

test("when array A is too small to fit B, merge throws error", () => {
  const act = () => merge([5, 7, 9, null], [1, 3, 5]);
  expect(act).toThrowError();
});

test("when array A has free space to fit exactly array B, merge works as expected", () => {
  const result = merge([5, 7, 9, null, null], [1, 8]);
  expect(result).toEqual([1, 5, 7, 8, 9]);
});

test("when array A has more free space than needed to fit array B, merge works as expected", () => {
  const result = merge([5, 7, 9, null, null, null], [1, 8]);
  expect(result).toEqual([1, 5, 7, 8, 9, null]);
});

test("merging two non-empty arrays with unique items works as expected", () => {
  const result = merge([5, 7, 9, null, null], [1, 8]);
  expect(result).toEqual([1, 5, 7, 8, 9]);
});

test("merging two non-empty arrays with duplicate items works as expected", () => {
  const result = merge([5, 5, 9, null, null], [1, 9]);
  expect(result).toEqual([1, 5, 5, 9, 9]);
});
