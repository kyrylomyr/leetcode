exports.areOneCharAway = (str1, str2) => {
    if (!str1 || !str2) {
        return false;
    }

    if (Math.abs(str1.length - str2.length) >= 2) {
        return false;
    }

    const { shortStr, longStr } = compareStrings(str1, str2);

    let diff = 0;
    let i = 0,
        j = 0;

    while (i < shortStr.length && j < longStr.length) {
        if (shortStr.charAt(i) !== longStr.charAt(j)) {
            diff++;

            if (longStr.length > shortStr.length) {
                j++;
                continue;
            }
        }

        if (diff > 1) {
            return false;
        }

        i++;
        j++;
    }

    return true;
};

function compareStrings(str1, str2) {
    return str1.length < str2.length ? { shortStr: str1, longStr: str2 } : { shortStr: str2, longStr: str1 };
}
