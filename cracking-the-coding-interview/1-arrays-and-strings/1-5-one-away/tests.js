var expect = require("chai").expect;

const solution = require("./solution.js");

describe("areOneCharAway", () => {
    it("when one of the strings is not provided", () => {
        const result = solution.areOneCharAway("str1");
        expect(result).to.be.false;
    });

    it("when one of the strings is null", () => {
        const result = solution.areOneCharAway(null, "str1");
        expect(result).to.be.false;
    });

    it("when lengths of the strings are different for more than 1 char", () => {
        const result = solution.areOneCharAway("hello", "hel");
        expect(result).to.be.false;
    });

    it("when 1 char was deleted from the middle of the first string", () => {
        const result = solution.areOneCharAway("pale", "ple");
        expect(result).to.be.true;
    });

    it("when 1 char was deleted from the end of the first string", () => {
        const result = solution.areOneCharAway("pales", "pale");
        expect(result).to.be.true;
    });

    it("when 1 char was replaced in the first string", () => {
        const result = solution.areOneCharAway("pale", "bale");
        expect(result).to.be.true;
    });

    it("when 2 chars were replaced in the first string", () => {
        const result = solution.areOneCharAway("pale", "bake");
        expect(result).to.be.false;
    });

    it("when 1 char was replaced in the first string, and 1 char was removed", () => {
        const result = solution.areOneCharAway("pales", "pels");
        expect(result).to.be.false;
    });
});
