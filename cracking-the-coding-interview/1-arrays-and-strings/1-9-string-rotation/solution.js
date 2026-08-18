exports.isRotation = (s1, s2) => {
    if (!s1 || !s2) {
        return undefined;
    }

    return (s1 + s1).includes(s2);
};
