var expect = require("chai").expect;

var { createFromDataArray, LinkedList, Node } = require("../../../data-structures/linked-list/singly-linked-list");

const solution1 = require("./solution1.js");
const solution2 = require("./solution2.js");

describe("solution1", () => {
    describe("sumLists", () => {
        const cornerCases = [
            [ null, null, null],
            [ null, 5, 5],
            [ 5, null, 5],
            [ 5, undefined, undefined],
            [ undefined, 5, undefined],
            [ null, undefined, undefined],
            [ undefined, null, undefined],
        ];

        cornerCases.forEach((testCase) => {
            it("when lists can be null or undefined", () => {
                const head1 = testCase[0] ? new Node(testCase[0]) : testCase[0];
                const head2 = testCase[1] ? new Node(testCase[1]) : testCase[1];
                
                const sumHead = solution1.sumLists(head1, head2);

                const expected = testCase[2] ? new Node(testCase[2]) : testCase[2];
                expect(sumHead).to.eql(expected);
            });
        });

        it("when two lists with equal length", () => {
            const list1 = createFromDataArray([7, 1, 6]);
            const list2 = createFromDataArray([5, 9, 2]);
            
            const sumHead = solution1.sumLists(list1.head, list2.head);
            
            const sumList = new LinkedList(sumHead);
            expect(sumList.toArray()).to.eql([2, 1, 9]);
        });

        it("when two lists with different length", () => {
            const list1 = createFromDataArray([7, 1, 8]);
            const list2 = createFromDataArray([9, 2]);
            
            const sumHead = solution1.sumLists(list1.head, list2.head);
            
            const sumList = new LinkedList(sumHead);
            expect(sumList.toArray()).to.eql([6, 4, 8]);
        });

        it("when two lists result in a longer sum", () => {
            const list1 = createFromDataArray([1, 5, 9]);
            const list2 = createFromDataArray([3, 6]);
            
            const sumHead = solution1.sumLists(list1.head, list2.head);
            
            const sumList = new LinkedList(sumHead);
            expect(sumList.toArray()).to.eql([4, 1, 0, 1]);
        });
    });
});

describe("solution2", () => {
    describe("sumLists", () => {
        const cornerCases = [
            [ null, null, null],
            [ null, 5, 5],
            [ 5, null, 5],
            [ 5, undefined, undefined],
            [ undefined, 5, undefined],
            [ null, undefined, undefined],
            [ undefined, null, undefined],
        ];

        cornerCases.forEach((testCase) => {
            it("when lists can be null or undefined", () => {
                const head1 = testCase[0] ? new Node(testCase[0]) : testCase[0];
                const head2 = testCase[1] ? new Node(testCase[1]) : testCase[1];
                
                const sumHead = solution2.sumLists(head1, head2);

                const expected = testCase[2] ? new Node(testCase[2]) : testCase[2];
                expect(sumHead).to.eql(expected);
            });
        });

        it("when two lists with equal length", () => {
            const list1 = createFromDataArray([6, 1, 7]);
            const list2 = createFromDataArray([2, 9, 5]);
            
            const sumHead = solution2.sumLists(list1.head, list2.head);
            
            const sumList = new LinkedList(sumHead);
            expect(sumList.toArray()).to.eql([9, 1, 2]);
        });

        it("when two lists with different length", () => {
            const list1 = createFromDataArray([8, 1, 7]);
            const list2 = createFromDataArray([2, 9]);
            
            const sumHead = solution2.sumLists(list1.head, list2.head);
            
            const sumList = new LinkedList(sumHead);
            expect(sumList.toArray()).to.eql([8, 4, 6]);
        });

        it("when two lists result in a longer sum", () => {
            const list1 = createFromDataArray([9, 5, 1]);
            const list2 = createFromDataArray([6, 3]);
            
            const sumHead = solution2.sumLists(list1.head, list2.head);
            
            const sumList = new LinkedList(sumHead);
            expect(sumList.toArray()).to.eql([1, 0, 1, 4]);
        });
    });
});