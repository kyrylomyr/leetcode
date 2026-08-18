class Node {
    constructor(data, next = null) {
        this.data = data;
        this.next = next;
    }
}

class LinkedList {
    constructor(head = null) {
        this.head = head;
    }

    getAt(index) {
        if (index < 0) {
            throw "Index can not be negative";
        }

        if (index === 0) {
            return this.head;
        }

        let i = 0;
        let node = this.head;
        while (node) {
            if (i === index) {
                return node;
            }

            i++;
            node = node.next;
        }

        return null;
    }

    insertAtStart(data) {
        const node = new Node(data, this.head);
        this.head = node;
    }

    insertAtEnd(data) {
        const node = new Node(data);

        if (!this.head) {
            this.head = node;
            return;
        }

        let tail = this.head;
        while (tail.next !== null) {
            tail = tail.next;
        }

        tail.next = node;
    }

    insertAt(index, data) {
        if (index < 0) {
            throw "Index can not be negative";
        }

        if (index === 0 || !this.head) {
            this.insertAtStart(data);
            return;
        }

        const node = new Node(data);

        const previous = this.getAt(index - 1);
        node.next = previous.next;
        previous.next = node;
    }

    deleteStart() {
        if (!this.head) {
            return;
        }

        this.head = this.head.next;
    }

    deleteEnd() {
        if (!this.head) {
            return;
        }

        if (!this.head.next) {
            this.head = null;
            return;
        }

        let previous = this.head;
        let tail = this.head.next;

        while (tail.next !== null) {
            previous = tail;
            tail = tail.next;
        }

        previous.next = null;
    }

    deleteAt(index) {
        if (index < 0) {
            throw "Index can not be negative";
        }

        if (!this.head) {
            return;
        }

        if (index === 0) {
            this.head = this.head.next;
        }

        const previous = this.getAt(index - 1);
        if (!previous || !previous.next) {
            return;
        }

        previous.next = previous.next.next;
    }

    toArray() {
        const dataArray = [];

        let node = this.head;
        while (node) {
            dataArray.push(node.data);
            node = node.next;
        }

        return dataArray;
    }
}

const createFromDataArray = (data) => {
    const linkedList = new LinkedList();

    data.forEach(item => {
        linkedList.insertAtEnd(item);
    });

    return linkedList;
}

exports.Node = Node;
exports.LinkedList = LinkedList;
exports.createFromDataArray = createFromDataArray;