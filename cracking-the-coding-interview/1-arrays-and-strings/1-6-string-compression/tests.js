var expect = require("chai").expect;

const solution = require("./solution.js");

describe("compress", () => {
    it("when strings is not provided", () => {
        const result = solution.compress("str1");
        expect(result).to.eql("str1");
    });

    it("when strings is empty", () => {
        const result = solution.compress("");
        expect(result).to.eql("");
    });

    it("when strings is compressable", () => {
        const result = solution.compress("aaabccdddddddeeeee");
        expect(result).to.eql("a3b1c2d7e5");
    });

    it("when strings has 2 chars", () => {
        const result = solution.compress("aa");
        expect(result).to.eql("aa");
    });

    it("when strings becomes longer after compression", () => {
        const result = solution.compress("aaabbccde");
        expect(result).to.eql("aaabbccde");
    });

    it("when strings is not compressable", () => {
        const result = solution.compress("abcde");
        expect(result).to.eql("abcde");
    });
});
