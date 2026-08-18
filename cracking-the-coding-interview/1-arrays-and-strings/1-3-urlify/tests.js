var expect = require("chai").expect;

const solution = require("./solution.js");

describe("urlify", () => {
    it("when string length is 0 should return the original string", () => {
        const result = solution.urlify("", 0);
        expect(result).to.eql("");
    });

    it("when string does not have spaces should return the original string", () => {
        const str = "original";
        const strArray = Array.from(str);

        const result = solution.urlify(strArray, str.length);
        const strResult = result.join("");

        expect(strResult).to.eql(str);
    });

    it("when string has spaces should return string with spaces replaced by %20", () => {
        const str = "hello how are you";
        const strArray = Array.from(str);

        const result = solution.urlify(strArray, str.length);
        const strResult = result.join("");

        expect(strResult).to.eql("hello%20how%20are%20you");
    });
});
