exports.getNode = (list, k) => {
    if (!list || !k || k < 1) {
        throw "Invalid arguments";
    }

    if (!list.head) {
        return null;
    }

    let node = list.head;
    let count = 0;
    while (node) {
        count++;
        node = node.next;
    }

    if (k > count) {
        return null;
    }

    node = list.head;
    count -= k;
    while (count > 0) {
        count--;
        node = node.next;
    }

    return node;
};
