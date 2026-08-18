var { Node } = require("../../../data-structures/linked-list/singly-linked-list");

const sumLists = (head1, head2) => {
    if (head1 === null) {
        return head2;
    }

    if (head2 === null) {
        return head1;
    }

    if (head1 === undefined || head2 === undefined) {
        return undefined;
    }

    let node1 = head1;
    let node2 = head2;

    // To simplify logic inside loop, the fake node will be skipped before returning result
    let head = new Node();
    let tail = head;

    let carry = 0;

    while (node1 !== null || node2 !== null) {
        let sum = carry;

        if (node1 !== null) {
            sum += node1.data;
        }

        if (node2 !== null) {
            sum += node2.data;
        }

        const node = new Node(sum % 10);
        tail.next = node;
        tail = node;

        carry = sum >= 10 ? 1 : 0;

        if (node1 !== null) {
            node1 = node1.next;
        }

        if (node2 !== null) {
            node2 = node2.next;
        }
    }

    if (carry === 1) {
        const node = new Node(1);
        tail.next = node;
    }

    return head.next;
}

exports.sumLists = sumLists;
