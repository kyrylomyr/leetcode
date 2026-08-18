const partition = (node, partitionValue) => {
    if (!node || !node.next) {
        return node;
    }

    let head = node;
    let tail = node;

    while (node) {
        const next = node.next;
        
        if (node.data < partitionValue) {
            node.next = head;
            head = node;
        } else {
            tail.next = node;
            tail = node;
        }

        node = next;
    }

    tail.next = null;

    return head;
}

exports.partition = partition;
