exports.getNode = (list, k) => {
    if (!list || !k || k < 1) {
        throw "Invalid arguments";
    }

    if (!list.head) {
        return null;
    }

    const result = goNextNode(list.head, k);
    return result.index === k ? result.node : null;
};

function goNextNode(node, k) {
    if (!node.next) {
        return { node, index: 1 };
    }

    const result = goNextNode(node.next, k);
    return result.index === k ? result : { node, index: result.index + 1 };
}
