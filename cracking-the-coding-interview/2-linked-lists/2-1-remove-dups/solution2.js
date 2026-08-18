exports.removeDuplicates = (list) => {
    if (!list || !list.head || !list.head.next) {
        return;
    }

    let leftNode = list.head;
    while (leftNode && leftNode.next) {
        let rightNode = leftNode;

        do {
            if (leftNode.data === rightNode.next.data) {
                rightNode.next = rightNode.next.next;
            } else {
                rightNode = rightNode.next;
            }
        } while (rightNode.next);

        leftNode = leftNode.next;
    }
};
