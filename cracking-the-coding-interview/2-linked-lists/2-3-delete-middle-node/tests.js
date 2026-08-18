var expect = require("chai").expect;

var { LinkedList } = require("../../data-structures/linked-list/singly-linked-list");

const solution = require("./solution.js");

describe("deleteNode", () => {
    it("when node is undefined", () => {
        const func = solution.deleteNode.bind();
        expect(func).not.to.throw;
    });

    it("when node is null", () => {
        const func = solution.deleteNode.bind(null);
        expect(func).not.to.throw;
    });

    it("when node is in the middle of the list", () => {
        const list = new LinkedList();
        list.insertAtStart("node3");
        list.insertAtStart("node2");
        list.insertAtStart("node1");

        solution.deleteNode(list.getAt(1));

        const dataArray = list.toArray();
        expect(dataArray).to.eql(["node1", "node3"]);
    });

    it("when node is the last one in the list", () => {
        const list = new LinkedList();
        list.insertAtStart("node3");
        list.insertAtStart("node2");
        list.insertAtStart("node1");

        solution.deleteNode(list.getAt(2));

        const dataArray = list.toArray();
        expect(dataArray).to.eql(["node1", "node2", "node3"]);

        const lastNode = list.getAt(2);
        expect(lastNode.deleted).to.be.true;
    });
});
