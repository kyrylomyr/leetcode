const { Stream } = require("../rank-from-stream.js");

test("tracking null changes nothing", () => {
  const stream = new Stream();

  stream.track(null);

  expect(stream.root).toBe(null);
});

test("getting rank of null returns null", () => {
  const stream = new Stream();
  stream.track(17);

  const rank = stream.getRankOfNumber(null);

  expect(rank).toBe(null);
});

test("getting rank before tracking any number returns null", () => {
  const stream = new Stream();

  const rank = stream.getRankOfNumber(null);

  expect(rank).toBe(null);
});

test.each([
  [1, 1],
  [3, 2],
  [4, 4]
])("getting rank of %d returns %d", (x, expected) => {
  const stream = new Stream();
  const streamNumbers = [5, 1, 4, 4, 5, 9, 7, 13, 3];
  for (const num of streamNumbers) {
    stream.track(num);
  }

  const rank = stream.getRankOfNumber(x);

  expect(rank).toBe(expected);
});
