var expect = require("chai").expect;

const solution = require("./solution.js");

describe("zeroMatrix", () => {
    it("when matrix is undefined", () => {
        const result = solution.zeroMatrix();
        expect(result).to.be.undefined;
    });

    it("when matrix is null", () => {
        const result = solution.zeroMatrix(null);
        expect(result).to.be.null;
    });

    it("when 5x5 matrix", () => {
        const matrix = [
            [1, 2, 3, 4, 5],
            [0, 7, 8, 9, 1],
            [1, 3, 0, 7, 0],
            [2, 4, 6, 8, 9],
            [1, 2, 5, 6, 8]
        ];

        const result = solution.zeroMatrix(matrix);
        expect(result).to.eql([
            [0, 2, 0, 4, 0],
            [0, 0, 0, 0, 0],
            [0, 0, 0, 0, 0],
            [0, 4, 0, 8, 0],
            [0, 2, 0, 6, 0]
        ]);
    });
});
