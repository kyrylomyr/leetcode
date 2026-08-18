exports.arePermuted = (str1, str2) => {
    if (str1.length !== str2.length) {
        return false;
    }

    if (str1.length === 0) {
        return true;
    }

    const used_chars = Array.from({ length: 128 }, () => 0);

    for (let i = 0; i < str1.length; i++) {
        const c1 = str1.charCodeAt(i);
        used_chars[c1]++;

        const c2 = str2.charCodeAt(i);
        used_chars[c2]--;
    }

    for (let i = 0; i < used_chars.length; i++) {
        if (used_chars[i] !== 0) {
            return false;
        }
    }

    return true;
};
