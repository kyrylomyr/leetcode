var expect = require("chai").expect;

var { LinkedList } = require("../../data-structures/linked-list/singly-linked-list");

const solutions = [
    {
        name: "Solution 1",
        module: require("./solution1.js")
    },
    {
        name: "Solution 2",
        module: require("./solution2.js")
    },
    {
        name: "Solution 3",
        module: require("./solution3.js")
    }
];

solutions.forEach((solution) => {
    describe(solution.name, () => {
        describe("getNode", () => {
            it("when list is undefined", () => {
                const func = solution.module.getNode.bind();
                expect(func).to.throw;
            });

            it("when list is null", () => {
                const func = solution.module.getNode.bind(null);
                expect(func).to.throw;
            });

            it("when list is empty", () => {
                const list = new LinkedList();

                const result = solution.module.getNode(list, 1);

                expect(result).to.be.null;
            });

            it("when k isn't defined", () => {
                const list = new LinkedList();
                list.insertAtStart("abc");

                const func = solution.module.getNode.bind(list);

                expect(func).to.throw;
            });

            it("when k is zero", () => {
                const list = new LinkedList();
                list.insertAtStart("abc");

                const func = solution.module.getNode.bind(list, 0);

                expect(func).to.throw;
            });

            it("when k is negative", () => {
                const list = new LinkedList();
                list.insertAtStart("abc");

                const func = solution.module.getNode.bind(list, -3);

                expect(func).to.throw;
            });

            it("when k is higher than nodes count", () => {
                const list = new LinkedList();
                list.insertAtStart("node3");
                list.insertAtStart("node2");
                list.insertAtStart("node1");

                const result = solution.module.getNode(list, 4);

                expect(result).to.null;
            });

            it("when k points to some middle node", () => {
                const list = new LinkedList();
                list.insertAtStart("node6");
                list.insertAtStart("node5");
                list.insertAtStart("node4");
                list.insertAtStart("node3");
                list.insertAtStart("node2");
                list.insertAtStart("node1");

                const result = solution.module.getNode(list, 3);

                expect(result.data).to.eql("node4");
            });

            it("when k points to the last node", () => {
                const list = new LinkedList();
                list.insertAtStart("node6");
                list.insertAtStart("node5");
                list.insertAtStart("node4");
                list.insertAtStart("node3");
                list.insertAtStart("node2");
                list.insertAtStart("node1");

                const result = solution.module.getNode(list, 1);

                expect(result.data).to.eql("node6");
            });

            it("when k points to the first node", () => {
                const list = new LinkedList();
                list.insertAtStart("node6");
                list.insertAtStart("node5");
                list.insertAtStart("node4");
                list.insertAtStart("node3");
                list.insertAtStart("node2");
                list.insertAtStart("node1");

                const result = solution.module.getNode(list, 6);

                expect(result.data).to.eql("node1");
            });
        });
    });
});
