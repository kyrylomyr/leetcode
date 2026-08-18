var expect = require("chai").expect;

var { Node, LinkedList, createFromDataArray } = require("../../../data-structures/linked-list/singly-linked-list");

const solution = require("./solution.js");

describe("detectLoop", () => {
    it("when the list is undefined", () => {
        const result = solution.detectLoop(undefined);
        expect(result).to.not.exist;
    });

    it("when the list is null", () => {
        const result = solution.detectLoop(null);
        expect(result).to.not.exist;
    });

    it("when list does not have loop", () => {
        const list = createFromDataArray([1, 2, 3, 4, 5]);
        const result = solution.detectLoop(list.head);
        expect(result).to.be.null;
    });

    it("when list has a single node", () => {
        const node = new Node(1);
        const result = solution.detectLoop(node);
        expect(result).to.be.null;
    });

    it("when list has a short loop", () => {
        const node1 = new Node(1);
        const node2 = new Node(2);
        const node3 = new Node(3);
        const node4 = new Node(4);
        const node5 = new Node(5);
        const node6 = new Node(6);
        const node7 = new Node(7);

        node1.next = node2;
        node2.next = node3;
        node3.next = node4;
        node4.next = node5;
        node5.next = node6;
        node6.next = node7;
        node7.next = node5;
        
        const loopHead = solution.detectLoop(node1);

        expect(loopHead).to.equal(node5);
    });

    it("when list has a long loop", () => {
        const node1 = new Node(1);
        const node2 = new Node(2);
        const node3 = new Node(3);
        const node4 = new Node(4);
        const node5 = new Node(5);
        const node6 = new Node(6);
        const node7 = new Node(7);

        node1.next = node2;
        node2.next = node3;
        node3.next = node4;
        node4.next = node5;
        node5.next = node6;
        node6.next = node7;
        node7.next = node3;
        
        const loopHead = solution.detectLoop(node1);

        expect(loopHead).to.equal(node3);
    });
});
