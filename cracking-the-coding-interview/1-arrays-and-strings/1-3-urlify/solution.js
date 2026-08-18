exports.urlify = (str, length) => {
    if (length === 0) {
        return str;
    }

    let spaces = 0;
    for (let i = 0; i < length; i++) {
        if (str[i] === " ") {
            spaces++;
        }
    }

    if (spaces === 0) {
        return str;
    }

    // each %20 consumes 3 positions previously occupied by space (1 position)
    const extraChars = spaces * 3 - spaces;

    let shiftIndex = length + extraChars - 1;
    for (let stringIndex = length - 1; stringIndex >= 0; stringIndex--) {
        if (str[stringIndex] !== " ") {
            str[shiftIndex] = str[stringIndex];
            shiftIndex--;
        } else {
            // Can be generalized.
            str[shiftIndex] = "0";
            str[shiftIndex - 1] = "2";
            str[shiftIndex - 2] = "%";
            shiftIndex -= 3;
        }

        if (shiftIndex < stringIndex) {
            break;
        }
    }

    return str;
};
