/*

 4     *           4 -   4  = 0    +- 0
 3    *|*          4 -   3  = 1    +- 1
 2   * | *         4 -   2  = 2    +- 2
 1  *  |  *        4 -   1  = 3    +- 3
 0 *---о---*       4 -   0  = 4    +- 4
-1  *  |  *        4 - |-1| = 3    +- 3
-2   * | *         4 - |-2| = 2    +- 2
-3    *|*          4 - |-3| = 1    +- 1
-4     *           4 - |-4| = 0    +- 0

*/

function drawDiamond(size) {
    const maxPosition = size - 1;
    for (let row = maxPosition; row >= -maxPosition; row--) {
        for (let column = -maxPosition; column <= maxPosition; column++) {
            if (Math.abs(column) === maxPosition - Math.abs(row)) {
                process.stdout.write("*");
            } else {
                process.stdout.write(" ");
            }
        }
        process.stdout.write("\n");
    }
}

drawDiamond(5);
