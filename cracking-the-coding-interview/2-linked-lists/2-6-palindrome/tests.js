var expect = require("chai").expect;

var { Node, LinkedList, createFromDataArray } = require("../../../data-structures/linked-list/singly-linked-list");

const solution = require("./solution.js");

describe("isPalindrome", () => {
    it("when node is undefined", () => {
        const result = solution.isPalindrome(undefined);
        expect(result).to.be.undefined;
    });

    it("when node is null", () => {
        const result = solution.isPalindrome(null);
        expect(result).to.be.null;
    });

    it("when single node", () => {
        const node = new Node('T');
        const result = solution.isPalindrome(node);
        expect(result).to.be.true;
    });

    it("when palindrome with odd number of chars", () => {
        const list = createFromDataArray(['T', 'E', 'N', 'E', 'T']);
        const result = solution.isPalindrome(list.head);
        expect(result).to.be.true;
    });

    it("when palindrome with even number of chars", () => {
        const list = createFromDataArray(['N', 'O', 'O', 'N']);
        const result = solution.isPalindrome(list.head);
        expect(result).to.be.true;
    });

    it("when not palindrome with odd number of chars", () => {
        const list = createFromDataArray(['D', 'O', 'G']);
        const result = solution.isPalindrome(list.head);
        expect(result).to.be.false;
    });

    it("when not palindrome with even number of chars", () => {
        const list = createFromDataArray(['C', 'O', 'D', 'E']);
        const result = solution.isPalindrome(list.head);
        expect(result).to.be.false;
    });
});
