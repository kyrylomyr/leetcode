const findIntersection = (head1, head2) => {
    if (head1 === undefined || head2 === undefined) {
        return undefined;
    }

    if (head1 === null || head2 === null) {
        return null;
    }

    const length1 = calcLength(head1);
    const length2 = calcLength(head2);
    
    let node1 = head1;
    let node2 = head2;

    if (length1 > length2) {
        node1 = skipNodes(node1, length1 - length2);
    }
    else if (length2 > length1) {
        node2 = skipNodes(node2, length2 - length1);
    }

    while (node1 && node2) {
        if (Object.is(node1, node2))
        {
            return node1;
        }

        node1 = node1.next;
        node2 = node2.next;
    }

    return null;
}

const calcLength = (head) => {
    let length = 0;
    let node = head;

    while (node) {
        length++;
        node = node.next;
    }

    return length;
}

const skipNodes = (head, n) => {
    let node = head;

    while (n > 0) {
        node = node.next;
        n--;
    }

    return node;
}

exports.findIntersection = findIntersection;
