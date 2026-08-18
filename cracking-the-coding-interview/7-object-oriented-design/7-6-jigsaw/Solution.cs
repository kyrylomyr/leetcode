public enum EdgeType { Flat, In, Out }

public class Edge
{
    public Edge(EdgeType type) => Type = type;

    public EdgeType Type { get; }

    public bool FitsWith(Edge edge) => throw new NotImplementedException();
}

public class Piece
{
    private int flatEdgesCount;

    public Piece(Edge[] edges)
    {
        Edges = edges;
        flatEdgesCount = Edges.Count(ed => ed.Type == EdgeType.Flat);
    }

    // An array of 4 items in the following order: top, right, bottom, left edge.
    public Edge[] Edges { get; }

    public void Rotate(int rotations)
    {
        // Rotation is done by shifting Edges items in one or another direction depends on input value.
    }

    public bool IsCornerPiece => flatEdgesCount == 2;

    public bool IsSidePiece => flatEdgesCount == 1;

    public bool IsInnerPiece => flatEdgesCount == 4;
}

public class Puzzle
{
    private readonly LinkedList<Piece> unallocatedPieces;
    private readonly Piece[,] board;

    public Puzzle(int n, int m, IEnumerable<Piece> pieces)
    {
        unallocatedPieces = new(pieces);
        board = new Piece[n, m];
    }

    public Piece[,] Solve()
    {
        // We can start solving the puzzle by making a few optimizations like humans do:
        // 1. Find all 4 corner pieces using the property IsCornerPiece.
        // 2. Find all side pieces using the property IsSidePiece.
        // 3. Place the rest inner pieces separately.
        // 
        // The most straightforward solution is
        // 1. Place the random corner piece.
        // 2. Iterate through all the side pieces for each next cell and allocate them all.
        // We might need to rotate the board here.
        // 3. Iterate for all inner pieces similar way.
        // 
        // Additional optimizations include taking into account edge types and
        // forming some clusters of jointed pieces.

        return board;
    }

    private void AllocatePiece(Piece piece, int x, int y)
    {
        // Rotate piece correctly...

        board[x, y] = piece;
        unallocatedPieces.Remove(piece);
    }

    private void RotatePiecesInBoard()
    {
        // Since the board can have a rectangle form, we might face a situation that
        // allocated side pieces belong to the wrong side.
        // In this case, we need to "rotate" the whole allocated picture one time.
    }
}