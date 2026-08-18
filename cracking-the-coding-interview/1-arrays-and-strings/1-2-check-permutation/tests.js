var expect = require("chai").expect;

const solution = require("./solution.js");

describe("arePermuted", () => {
    it("when strings have different length should return false", () => {
        const str1 = "hello world";
        const str2 = "first application";
        const result = solution.arePermuted(str1, str2);
        expect(result).to.be.false;
    });

    it("when strings are empty should return true", () => {
        const result = solution.arePermuted("", "");
        expect(result).to.be.true;
    });

    it("when strings have different characters should return false", () => {
        const str1 = "hello world";
        const str2 = "how are you";
        const result = solution.arePermuted(str1, str2);
        expect(result).to.be.false;
    });

    it("when strings are permuted should return true", () => {
        const str1 = "hello world";
        const str2 = "lol helowrd";
        const result = solution.arePermuted(str1, str2);
        expect(result).to.be.true;
    });
});
