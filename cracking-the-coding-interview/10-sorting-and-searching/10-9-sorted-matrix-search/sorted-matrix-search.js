const find = (matrix, item) => {
  if (!matrix) {
    return matrix;
  }

  if (matrix.rows === 0 || matrix.columns === 0) {
    return null;
  }

  if (!item) {
    return item;
  }

  const rectanglesToSearch = [new Rectangle(new Point(0, 0), new Point(matrix.rows - 1, matrix.columns - 1))];

  while (rectanglesToSearch.length > 0) {
    const rect = rectanglesToSearch.pop();

    if (rect.topLeftPoint.row === rect.bottomRightPoint.row) {
      if (matrix.getItem(rect.topLeftPoint) === item) {
        return rect.topLeftPoint;
      }

      continue;
    }

    let [from, to] = getDiagonal(rect);
    let mid;

    while (from.row <= to.row) {
      mid = getMiddlePoint(from, to);
      const midItem = matrix.getItem(mid);
      if (item < midItem) {
        to = new Point(mid.row - 1, mid.column - 1);
      } else if (item > midItem) {
        from = new Point(mid.row + 1, mid.column + 1);
      } else {
        return mid;
      }
    }

    const newRectangles = from.row < to.row ? partitionRectangle(rect, from, to) : partitionRectangle(rect, to, from);
    for (const newRect of newRectangles) {
      rectanglesToSearch.push(newRect);
    }
  }

  return new Point(-1, -1);
};

const getDiagonal = (rect) => {
  const minDiff = Math.min(
    rect.bottomRightPoint.row - rect.topLeftPoint.row,
    rect.bottomRightPoint.column - rect.topLeftPoint.column
  );

  const bottomRightPoint = new Point(rect.topLeftPoint.row + minDiff, rect.topLeftPoint.column + minDiff);

  return [rect.topLeftPoint, bottomRightPoint];
};

const getMiddlePoint = (point1, point2) =>
  new Point((point1.row + point2.row) >> 1, (point1.column + point2.column) >> 1);

const partitionRectangle = (initialRect, topPoint, bottomPoint) => {
  const newRectangles = [];

  if (topPoint.column < initialRect.bottomRightPoint.column) {
    newRectangles.push(
      new Rectangle(
        new Point(initialRect.topLeftPoint.row, topPoint.column + 1),
        new Point(topPoint.row, initialRect.bottomRightPoint.column)
      )
    );
  }

  if (bottomPoint.column > initialRect.topLeftPoint.column) {
    newRectangles.push(
      new Rectangle(
        new Point(bottomPoint.row, initialRect.topLeftPoint.column),
        new Point(initialRect.bottomRightPoint.row, bottomPoint.column - 1)
      )
    );
  }

  return newRectangles;
};

class Matrix {
  #array;

  constructor(array) {
    this.#array = array;
    this.rows = array.length;
    this.columns = this.rows === 0 ? 0 : array[0].length;
  }

  getItem(point) {
    return this.#array[point.row][point.column];
  }
}

class Rectangle {
  constructor(topLeftPoint, bottomRightPoint) {
    this.topLeftPoint = topLeftPoint;
    this.bottomRightPoint = bottomRightPoint;
  }
}

class Point {
  constructor(row, column) {
    this.row = row;
    this.column = column;
  }
}

exports.Matrix = Matrix;
exports.Rectangle = Rectangle;
exports.Point = Point;

exports.find = find;
exports.getDiagonal = getDiagonal;
exports.getMiddlePoint = getMiddlePoint;
