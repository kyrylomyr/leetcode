exports.removeDuplicates = (list) => {
    if (!list || !list.head || !list.head.next) {
        return;
    }

    const set = new Set();

    let node = list.head;
    set.add(node.data);

    while (node.next) {
        if (set.has(node.next.data)) {
            node.next = node.next.next;
        } else {
            set.add(node.next.data);
            node = node.next;
        }
    }
};
