var expect = require("chai").expect;

const solution = require("./solution.js");

describe("isRotation", () => {
    it("when one of the strings is null or undefined", () => {
        const result = solution.isRotation(null);
        expect(result).to.be.undefined;
    });

    it("when s2 is a rotation of s1", () => {
        const result = solution.isRotation("waterbottle", "erbottlewat");
        expect(result).to.be.true;
    });

    it("when s2 isn't a rotation of s1", () => {
        const result = solution.isRotation("waterbottle", "watbottleer");
        expect(result).to.be.false;
    });
});
