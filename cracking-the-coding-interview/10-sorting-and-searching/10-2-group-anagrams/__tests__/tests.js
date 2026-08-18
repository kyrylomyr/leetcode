const { groupAnagrams } = require("../group-anagrams.js");

test("grouping null array returns null", () => {
  const words = groupAnagrams(null);
  expect(words).toBe(null);
});

test("grouping empty array returns empty array", () => {
  const words = groupAnagrams([]);
  expect(words).toEqual([]);
});

test("grouping array without anagrams returns array with same words", () => {
  const words = groupAnagrams(["evil", "restful", "coronavirus"]);
  expect(words).toEqual(["evil", "restful", "coronavirus"]);
});

test("grouping array with anagrams returns array where all anagrams are grouped", () => {
  const words = groupAnagrams(["evil", "cheater", "restful", "vile", "coronavirus", "fluster", "teacher"]);
  expect(words).toEqual(["evil", "vile", "cheater", "teacher", "restful", "fluster", "coronavirus"]);
});
