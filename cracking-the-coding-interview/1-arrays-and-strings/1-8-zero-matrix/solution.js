exports.zeroMatrix = (matrix) => {
    if (!matrix) {
        return matrix;
    }

    const zeroRows = new Set(), zeroColumns = new Set();

    // Collect where zeros are placed.
    for (let row = 0; row < matrix.length; row++) {
        for (let col = 0; col < matrix[row].length; col++) {
            if (matrix[row][col] === 0) {
                zeroRows.add(row);
                zeroColumns.add(col);
            }
        }
    }

    // Zero rows.
    for (let row of zeroRows) {
        for (let col = 0; col < matrix[row].length; col++) {
            matrix[row][col] = 0;
        }
    }

    // Zero columns.
    for (let col of zeroColumns) {
        for (let row = 0; row < matrix.length; row++) {
            matrix[row][col] = 0;
        }
    }

    return matrix;
};
