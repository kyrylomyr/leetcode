var expect = require("chai").expect;

var { Node, LinkedList, createFromDataArray } = require("../../../data-structures/linked-list/singly-linked-list");

const solution = require("./solution.js");

describe("findIntersection", () => {
    it("when first list is undefined", () => {
        const result = solution.findIntersection(undefined, new Node(1));
        expect(result).to.be.undefined;
    });

    it("when second list is undefined", () => {
        const result = solution.findIntersection(new Node(1), undefined);
        expect(result).to.be.undefined;
    });

    it("when first list is null", () => {
        const result = solution.findIntersection(null, new Node(1));
        expect(result).to.be.null;
    });

    it("when second list is null", () => {
        const result = solution.findIntersection(new Node(1), null);
        expect(result).to.be.null;
    });

    it("when lists with the same length do not intersect", () => {
        const list1 = createFromDataArray([1, 2, 3]);
        const list2 = createFromDataArray([1, 2, 3]);

        const result = solution.findIntersection(list1.head, list2.head);

        expect(result).to.be.null;
    });

    it("when lists with different length do not intersect", () => {
        const list1 = createFromDataArray([1, 2, 3, 4]);
        const list2 = createFromDataArray([1, 2]);

        const result = solution.findIntersection(list1.head, list2.head);

        expect(result).to.be.null;
    });

    it("when lists with the same length intersect", () => {
        const node11 = new Node(1);
        const node12 = new Node(2);
        const node3 = new Node(3);
        const node4 = new Node(4);

        const node21 = new Node(1);
        const node22 = new Node(2);

        node11.next = node12;
        node12.next = node3;
        node3.next = node4;

        node21.next = node22;
        node22.next = node3;
        
        const intersection = solution.findIntersection(node11, node21);

        const intersectionList = new LinkedList(intersection);
        expect(intersectionList.toArray()).to.eql([3, 4]);
    });

    it("when lists with different length intersect", () => {
        const node12 = new Node(1);
        const node3 = new Node(3);
        const node4 = new Node(4);

        const node21 = new Node(1);
        const node22 = new Node(2);

        node12.next = node3;
        node3.next = node4;

        node21.next = node22;
        node22.next = node3;
        
        const intersection = solution.findIntersection(node12, node21);

        const intersectionList = new LinkedList(intersection);
        expect(intersectionList.toArray()).to.eql([3, 4]);
    });
});
