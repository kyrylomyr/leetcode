const groupAnagrams = (words) => {
  if (!words || words.length === 0) {
    return words;
  }

  const wordsMap = new Map();

  for (const word of words) {
    const key = getKey(word);
    const mappedWords = wordsMap.get(key) || [];
    mappedWords.push(word);
    wordsMap.set(key, mappedWords);
  }

  return [...wordsMap].map(([_, mappedWords]) => mappedWords).flat();
};

const getKey = (word) => [...word.toLowerCase()].sort().join('');

exports.groupAnagrams = groupAnagrams;
