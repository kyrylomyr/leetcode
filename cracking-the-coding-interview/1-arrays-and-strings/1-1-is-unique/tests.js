var expect = require("chai").expect;

const solutions = [
    {
        name: "Solution 1",
        module: require("./solution1.js")
    },
    {
        name: "Solution 2",
        module: require("./solution2.js")
    },
    {
        name: "Solution 3",
        module: require("./solution3.js")
    }
];

solutions.forEach((solution) => {
    describe(solution.name, () => {
        describe("isUnique", () => {
            it("when string has more than 128 characters (ASCII table) should return false", () => {
                const str = "hello world hello world hello world hello world hello world hello world hello world hello world hello world hello world hello world";
                const result = solution.module.isUnique(str);
                expect(result).to.be.false;
            });

            it("when string with unique characters should return true", () => {
                const str = "this world";
                const result = solution.module.isUnique(str);
                expect(result).to.be.true;
            });

            it("when string has duplicate characters should return false", () => {
                const str = "hello world";
                const result = solution.module.isUnique(str);
                expect(result).to.be.false;
            });
        });
    });
});
