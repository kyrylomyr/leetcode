exports.compress = (str) => {
    if (!str || str.length <= 2) {
        return str;
    }

    let compressed = "";

    let i = 0; j = 1;
    while (i < str.length) {
        const c = str.charAt(i);
        if (str.charAt(j) !== c || j === str.length) {
            compressed += `${c}${j - i}`;
            i = j;
        } else {
            j++;
        }
    }

    return compressed.length < str.length ? compressed : str;
};
