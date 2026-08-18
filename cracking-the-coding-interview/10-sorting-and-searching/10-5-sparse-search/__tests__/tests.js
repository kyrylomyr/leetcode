const { find } = require("../sparse-search.js");

test("searching in null array throws error", () => {
  const act = () => find(null, "word");
  expect(act).toThrowError();
});

test("searching in empty array returns -1", () => {
  const index = find([], "word");
  expect(index).toBe(-1);
});

test("searching for null in array returns null", () => {
  const index = find(["", "", "", "about", "", "", "car", "down", ""], null);
  expect(index).toBe(null);
});

test("searching existing string returns its index", () => {
  const index = find(["", "", "", "about", "", "", "car", "down", ""], "about");
  expect(index).toBe(3);
});

test("searching non-existing string returns -1", () => {
  const index = find(["", "", "", "about", "", "", "car", "down", ""], "house");
  expect(index).toBe(-1);
});

test("searching existing string in array with single string returns 0", () => {
  const index = find(["car"], "car");
  expect(index).toBe(0);
});

test("searching empty string in array with single empty string returns 0", () => {
  const index = find([""], "");
  expect(index).toBe(0);
});

test("searching non-existing string in array with single string returns -1", () => {
  const index = find(["car"], "house");
  expect(index).toBe(-1);
});

test("searching string in array with only duplicates returns any index", () => {
  const index = find(["car", "car", "car"], "car");
  expect([0, 1, 2]).toContain(index);
});

test("searching string in array with duplicates returns index of any of them", () => {
  const index = find(["", "", "", "about", "", "car", "car", "down", ""], "car");
  expect([5, 6]).toContain(index);
});

test("searching empty string in array returns index of any of them", () => {
  const index = find(["", "", "", "about", "", "car", "car", "down", ""], "");
  expect([0, 1, 2, 4, 8]).toContain(index);
});
