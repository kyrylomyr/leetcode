var expect = require("chai").expect;

const solution = require("./solution.js");

describe("hasPalindromes", () => {
    it("when string length is empty should return false", () => {
        const result = solution.hasPalindromes("");
        expect(result).to.be.false;
    });

    it("when string length is even, it has palindromes and there are no spaces should return true", () => {
        const str = "teammeat";
        const result = solution.hasPalindromes(str);
        expect(result).to.be.true;
    });

    it("when string length without spaces is even, it has palindromes and there are spaces should return true", () => {
        const str = "teamm eat";
        const result = solution.hasPalindromes(str);
        expect(result).to.be.true;
    });

    it("when string length is odd, it has palindromes and there are no spaces should return true", () => {
        const str = "teameat";
        const result = solution.hasPalindromes(str);
        expect(result).to.be.true;
    });

    it("when string length without spaces is odd, it has palindromes and there are spaces should return true", () => {
        const str = "taco cat";
        const result = solution.hasPalindromes(str);
        expect(result).to.be.true;
    });

    it("when string length is even and it hasn't palindromes should return false", () => {
        const str = "tameat";
        const result = solution.hasPalindromes(str);
        expect(result).to.be.false;
    });

    it("when string length is odd and it hasn't palindromes should return false", () => {
        const str = "tam feat";
        const result = solution.hasPalindromes(str);
        expect(result).to.be.false;
    });
});
