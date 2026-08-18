const MAX_INTEGER = 32000;

const findDuplicates = (integers) => {
  if (!integers) {
    return null;
  }

  if (integers.length === 0) {
    return [];
  }

  const bitVectorSize = (MAX_INTEGER >> 5) + 1;
  const bitVector = new Array(bitVectorSize).fill(0);

  const duplicates = [];

  for (const integer of integers) {
    const bitVectorIndex = integer >> 5;
    const mask = bitmask(integer % 32);

    if ((bitVector[bitVectorIndex] & mask) !== 0) {
      duplicates.push(integer);
    } else {
      bitVector[bitVectorIndex] |= mask;
    }
  }

  return duplicates;
};

const bitmask = (bitIndex) => (-1 ^ (-1 >>> 1)) >>> (31 - bitIndex);

exports.findDuplicates = findDuplicates;
