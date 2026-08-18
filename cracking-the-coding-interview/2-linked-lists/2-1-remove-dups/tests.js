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
    }
];

solutions.forEach((solution) => {
    describe(solution.name, () => {
        describe("removeDuplicates", () => {
            it("when list is undefined", () => {
                solution.module.removeDuplicates();
            });

            it("when list is null", () => {
                solution.module.removeDuplicates(null);
            });

            it("when list is empty", () => {
                const list = new LinkedList();
                solution.module.removeDuplicates(list);
                expect(list.head).to.be.null;
            });

            it("when list has only one node", () => {
                const list = new LinkedList();
                list.insertAtStart("abc");

                solution.module.removeDuplicates(list);

                expect(list.head.data).to.eql("abc");
                expect(list.head.next).to.be.null;
            });

            it("when list with all duplicates", () => {
                const list = new LinkedList();
                list.insertAtStart("abc");
                list.insertAtStart("abc");
                list.insertAtStart("abc");

                solution.module.removeDuplicates(list);

                expect(list.toArray()).to.eql(["abc"]);
            });

            it("when list with duplicates", () => {
                const list = new LinkedList();
                list.insertAtStart("abc");
                list.insertAtStart("def");
                list.insertAtStart("abc");
                list.insertAtStart("abc");
                list.insertAtStart("123");
                list.insertAtStart("def");
                list.insertAtStart("123");

                solution.module.removeDuplicates(list);

                expect(list.toArray()).to.eql(["123", "def", "abc"]);
            });
        });
    });
});
