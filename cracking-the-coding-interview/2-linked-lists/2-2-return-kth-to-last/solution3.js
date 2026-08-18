exports.getNode = (list, k) => {
    if (!list || !k || k < 1) {
        throw "Invalid arguments";
    }

    if (!list.head) {
        return null;
    }

    let leftNode = list.head;
    let rightNode = list.head;
    let distance = 0;

    while (rightNode) {
        rightNode = rightNode.next;

        if (distance === k) {
            leftNode = leftNode.next;
        } else {
            distance++;
        }
    }

    return distance === k ? leftNode : null;
};
