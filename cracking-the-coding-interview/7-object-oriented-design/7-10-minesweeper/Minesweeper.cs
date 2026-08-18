public class Cell
{
    private Cell(int content) => Content = content;

    public static CreateBombCell() => new Cell(-1);

    public static CreateEmptyCell() => new Cell(0);

    public static CreateNumberCell() => new Cell(0);

    // -1 - bomb, 0 - empty cell, > 0 - number of bombs close by
    public int Content { get; }

    public bool IsOpen { get; private set; }

    public bool IsFlagged { get; private set; }

    public bool IsBomb => Content < 0;

    public void Open() => IsOpen = true;

    public void ToggleFlag() => IsFlagged = !IsFlagged;
}

public class Board
{
    private readonly int cellsCount;
    private readonly int bombsCount;

    private int openCellsCount = 0;
    private int flaggedCells = 0;

    public Board(int size, int bombs)
    {
        if (size <= 1)
        {
            throw new ArgumentException(nameof(size));
        }

        if (bombs <= 0)
        {
            throw new ArgumentException(nameof(bombs));
        }

        cellsCount = size * size;

        if (bombs >= cellsCount - 1)
        {
            throw new InvalidOperationException();
        }

        bombsCount = bombs;
        Cells = new Cells[size, size];
    }

    public Cell[,] Cells { get; }

    public int CellsLeftToOpen => cellsCount - openCellsCount;

    public int BombsLeftToFind => bombsCount - flaggedCells;

    public void Init()
    {
        // Create Cells...
    }

    public Cell OpenCell(int x, int y)
    {
        openCellsCount++;
        var cell = Cells[x, y];
        cell.Open();
        return cell;
    }

    public Cell ToggleCellFlag(int x, int y)
    {
        var cell = Cells[x, y];
        cell.ToggleFlag();
        if (cell.IsFlagged)
        {
            flaggedCells++;
        }
        else
        {
            flaggedCells--;
        }
    }
}

public class Display
{
    public void DrawBoard(Board board)
    {
        // Draw current state of the board...
    }
}

public enum GameState { New, Won, Lost, InProgress };

public class Game
{
    private Board board;
    private Display display;

    public GameState State { get; private set; }

    public void New(int size, int bombs)
    {
        board = new Board(size, bombs);
        display = new Display(board);
        State = GameState.New;

        board.Init();
    }

    public GameState OpenCell(int x, int y)
    {
        var cell = board.OpenCell(x, y);
        if (cell.IsBomb)
        {
            return State = GameState.Lost;
        }

        if (board.CellsLeftToOpen == board.BombsLeftToFind)
        {
            return State = GameState.Won;
        }

        return State = GameState.InProgress;
    }

    public GameState ToggleCellFlag(int x, int y)
    {
        board.ToggleCellFlag(x, y);

        if (board.CellsLeftToOpen == board.BombsLeftToFind)
        {
            return State = GameState.Won;
        }

        return State = GameState.InProgress;
    }
}