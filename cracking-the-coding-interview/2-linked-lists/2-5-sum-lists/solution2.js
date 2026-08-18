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

    let node1 = mirrorList(head1);
    let node2 = mirrorList(head2);

    let head = null;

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
        node.next = head;
        head = node;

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
        node.next = head;
        head = node;
    }

    return head;
}

const mirrorList = (head) => {
    let newHead = null;

    let node = head;

    while (node !== null) {
        const next = node.next;

        node.next = newHead;
        newHead = node;

        node = next;
    }

    return newHead;
}

exports.sumLists = sumLists;
