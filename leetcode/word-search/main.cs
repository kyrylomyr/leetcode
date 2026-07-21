public class Solution
{
    private const char VISITED = ' ';

    private char[][] board;
    private string word;

    // Complexity: O(N*3^L)
    // Memory: O(L)
    private bool Search(int row, int col, int index)
    {
        if (row < 0 || row >= board.Length || col < 0 || col >= board[row].Length)
        {
            return false;
        }

        var boardChar = board[row][col];
        if (boardChar == VISITED)
        {
            return false;
        }

        var wordChar = word[index];
        if (boardChar != wordChar)
        {
            return false;
        }

        if (index == word.Length - 1)
        {
            return true;
        }

        board[row][col] = VISITED;

        if (Search(row - 1, col, index + 1))
        {
            return true;
        }

        if (Search(row, col + 1, index + 1))
        {
            return true;
        }

        if (Search(row + 1, col, index + 1))
        {
            return true;
        }

        if (Search(row, col - 1, index + 1))
        {
            return true;
        }

        board[row][col] = boardChar;

        return false;
    }

    public bool Exist(char[][] board, string word)
    {
        this.board = board;
        this.word = word;

        for (var row = 0; row < board.Length; row++)
        for (var col = 0; col < board[row].Length; col++)
        {
            if (Search(row, col, 0))
            {
                return true;
            }
        }

        return false;
    }
}
