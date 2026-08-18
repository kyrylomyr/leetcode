exports.isUnique = (str) => {
    if (str.length > 128) {
        return false;
    }

    const used_chars = [];

    for (let i = 0; i < str.length; i++) {
        const c = str.charCodeAt(i);
        if (used_chars[c]) {
            return false;
        }

        used_chars[c] = true;
    }

    return true;
};
