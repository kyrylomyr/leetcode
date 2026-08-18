exports.hasPalindromes = (str) => {
    if (str.length === 0) {
        return false;
    }

    const lowerCaseStr = str.toLowerCase();

    const minCharCode = "a".charCodeAt(0);
    const maxCharCode = "z".charCodeAt(0);

    const used_chars = prepareUsedCharsArray(minCharCode, maxCharCode);

    for (let i = 0; i < lowerCaseStr.length; i++) {
        const code = lowerCaseStr.charCodeAt(i);
        if (minCharCode <= code <= maxCharCode) {
            used_chars[code - minCharCode]++;
        }
    }

    let oddCharsCount = 0;
    for (let i = 0; i < used_chars.length; i++) {
        if (used_chars[i] % 2 !== 0) {
            oddCharsCount++;
        }
    }

    return oddCharsCount <= 1;
};

function prepareUsedCharsArray(minCharCode, maxCharCode) {
    const length = maxCharCode - minCharCode + 1;
    return Array.from({ length }, () => 0);
}
