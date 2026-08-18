var expect = require("chai").expect;

const solution = require("./solution.js");

describe("rotateMatrix", () => {
    it("when matrix is undefined", () => {
        const result = solution.rotateMatrix();
        expect(result).to.be.undefined;
    });

    it("when matrix is null", () => {
        const result = solution.rotateMatrix(null);
        expect(result).to.be.null;
    });

    it("when 1x1 matrix", () => {
        const matrix = [[1]];

        const result = solution.rotateMatrix(matrix);
        expect(result).to.eql([[1]]);
    });

    it("when 2x2 matrix", () => {
        const matrix = [
            [1, 2],
            [4, 3]
        ];

        const result = solution.rotateMatrix(matrix);
        expect(result).to.eql([
            [4, 1],
            [3, 2]
        ]);
    });

    it("when 5x5 matrix", () => {
        const matrix = [
            [1, 2, 3, 4, 5],
            [6, 7, 8, 9, 10],
            [11, 12, 13, 14, 15],
            [16, 17, 18, 19, 20],
            [21, 22, 23, 24, 25]
        ];

        const result = solution.rotateMatrix(matrix);
        expect(result).to.eql([
            [21, 16, 11, 6, 1],
            [22, 17, 12, 7, 2],
            [23, 18, 13, 8, 3],
            [24, 19, 14, 9, 4],
            [25, 20, 15, 10, 5]
        ]);
    });
});
