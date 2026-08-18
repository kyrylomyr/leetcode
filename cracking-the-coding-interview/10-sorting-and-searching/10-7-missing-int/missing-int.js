// For simplicity, just use the array of integers instead of file.
const findMissingInt = (fileInts) => {
  if (!fileInts || fileInts.length === 0) {
    return null;
  }

  // Simplify algorithm to better illustrate the logic:
  // max number is 31 and we will use bit vector array with 4 bits in each item.
  // For the real task we need to take max integer (2^32 - 1)
  // and each item of the bit vector array could be bigger than 4 bits.
  const intCount = 32;
  const bitVectorSize = (intCount >> 2) + 1;
  const bitVector = new Array(bitVectorSize).fill(0);

  console.log(bitVectorSize);

  for (const fileInt of fileInts) {
    const bitVectorIndex = fileInt >> 2;
    const bitIndex = fileInt % 4;
    const mask = 1 << bitIndex;
    bitVector[bitVectorIndex] |= mask;
  }

  for (let i = 0; i < bitVectorSize; i++) {
    if (bitVector[i] !== 15) {
      for (let b = 0; b < 4; b++) {
        if ((bitVector[i] & (1 << b)) === 0) {
          return (i << 2) + b;
        }
      }
    }
  }

  return null;
};

exports.findMissingInt = findMissingInt;
