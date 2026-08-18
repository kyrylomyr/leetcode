exports.rotateMatrix = (matrix) => {
    if (!matrix) {
        return matrix;
    }

    for (let row = 0; row < Math.floor(matrix.length / 2); row++) {
        for (let col = row; col < matrix.length - 1 - row; col++) {
            rotateCells(matrix, row, col);
        }
    }

    return matrix;
};

function rotateCells(matrix, row, col) {
    const cell1 = { row, col };
    const cell2 = calculateNextCell(matrix, cell1.row, cell1.col);
    const cell3 = calculateNextCell(matrix, cell2.row, cell2.col);
    const cell4 = calculateNextCell(matrix, cell3.row, cell3.col);

    const tempValue = matrix[cell1.row][cell1.col];
    matrix[cell1.row][cell1.col] = matrix[cell4.row][cell4.col];
    matrix[cell4.row][cell4.col] = matrix[cell3.row][cell3.col];
    matrix[cell3.row][cell3.col] = matrix[cell2.row][cell2.col];
    matrix[cell2.row][cell2.col] = tempValue;
}

function calculateNextCell(matrix, row, col) {
    return { row: col, col: matrix.length - 1 - row };
}
