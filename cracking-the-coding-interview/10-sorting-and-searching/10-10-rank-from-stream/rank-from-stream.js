class Stream {
  root = null;

  track(x) {
    if (!x) {
      return;
    }

    if (this.root) {
      this.root.insert(x);
    } else {
      this.root = new Node(x);
    }
  }

  getRankOfNumber(x) {
    if (!x) {
      return null;
    }

    return this.root ? this.root.getRank(x) : null;
  }
}

class Node {
  value;
  left;
  right;
  leftSize = 0;

  constructor(value) {
    this.value = value;
  }

  insert(x) {
    if (x <= this.value) {
      if (this.left) {
        this.left.insert(x);
      } else {
        this.left = new Node(x);
      }
      this.leftSize++;
    } else {
      if (this.right) {
        this.right.insert(x);
      } else {
        this.right = new Node(x);
      }
    }
  }

  getRank(x) {
    if (x === this.value) {
      return this.leftSize + 1;
    }

    if (x < this.value) {
      return this.left ? this.left.getRank(x) : null;
    }

    const rightRank = this.right ? this.right.getRank(x) : null;
    return rightRank !== null ? this.leftSize + rightRank + 1 : null;
  }
}

exports.Stream = Stream;
