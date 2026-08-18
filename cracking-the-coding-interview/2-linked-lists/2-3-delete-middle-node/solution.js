exports.deleteNode = (node) => {
    if (!node) {
        return;
    }

    if (!node.next) {
        node.deleted = true;
    } else {
        node.data = node.next.data;
        node.next = node.next.next;
    }
};
