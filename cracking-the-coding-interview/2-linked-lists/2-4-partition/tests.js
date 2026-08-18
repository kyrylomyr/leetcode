var expect = require("chai").expect;

var { Node, LinkedList } = require("../../../data-structures/linked-list/singly-linked-list");

const solution = require("./solution.js");

describe("partition", () => {
    it("when node is undefined", () => {
        const result = solution.partition(undefined, 2);
        expect(result).to.not.exist;
    });

    it("when node is null", () => {
        const result = solution.partition(null, 2);
        expect(result).to.not.exist;
    });

    it("when single node", () => {
        const node = new Node(15, 7);
        
        const result = solution.partition(node);

        expect(result).to.exist;
        expect(result.data).to.equal(node.data);
    });

    it("when list with different values", () => {
        const initialList = new LinkedList();
        initialList.insertAtEnd(3);
        initialList.insertAtEnd(5);
        initialList.insertAtEnd(8);
        initialList.insertAtEnd(5);
        initialList.insertAtEnd(10);
        initialList.insertAtEnd(2);
        initialList.insertAtEnd(1);
        
        const resultListHead = solution.partition(initialList.head, 5);
        expect(resultListHead).to.exist;
        
        const resultList = new LinkedList(resultListHead);
        const dataArray = resultList.toArray();
        expect(dataArray).to.have.lengthOf(7);

        const leftPartition = dataArray.slice(0, 3);
        expect(leftPartition).to.have.members([1, 2, 3]);

        const rightPartition = dataArray.slice(3, 7);
        expect(rightPartition).to.have.members([5, 5, 8, 10]);
    });

    it("when list has only values for left partition", () => {
        const initialList = new LinkedList();
        initialList.insertAtEnd(1);
        initialList.insertAtEnd(2);
        initialList.insertAtEnd(3);
        
        const resultListHead = solution.partition(initialList.head, 5);
        expect(resultListHead).to.exist;
        
        const resultList = new LinkedList(resultListHead);
        const dataArray = resultList.toArray();
        expect(dataArray).to.have.lengthOf(3);
        expect(dataArray).to.have.members([1, 2, 3]);
    });

    it("when list has only values for right partition", () => {
        const initialList = new LinkedList();
        initialList.insertAtEnd(7);
        initialList.insertAtEnd(8);
        initialList.insertAtEnd(9);
        
        const resultListHead = solution.partition(initialList.head, 5);
        expect(resultListHead).to.exist;
        
        const resultList = new LinkedList(resultListHead);
        const dataArray = resultList.toArray();
        expect(dataArray).to.have.lengthOf(3);
        expect(dataArray).to.have.members([7, 8, 9]);
    });
});
