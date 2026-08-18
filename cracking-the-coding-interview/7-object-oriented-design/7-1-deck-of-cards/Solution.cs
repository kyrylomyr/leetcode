public interface ICard
{
    string Id { get; }

    string Title { get; }
}

public class Card : ICard
{
    public Card(string id, string title)
    {
        Id = id;
        Title = title;
    }

    public string Id { get; }

    public string Title { get; }
}

public interface IDeck
{
    IList<Card> Cards { get; }
}

public class Deck : IDeck
{
    public IList<Card> Cards { get; protected set; } = new List<Card>();
}

public interface IDeckFactory
{
    IDeck Create(string type);
}

public abstract class DeckFactory
{
    public abstract IDeck Create(string type);
}

public interface IPlayer
{
    string Name { get; }
}

public class Player : IPlayer
{
    public Player(string name) => Name = name;

    public string Name { get; }
}

public interface IGame
{
    IList<IPlayer> Players { get; }

    abstract void NewGame();

    abstract bool IsFinished();
}

public abstract class Game : IGame
{
    protected IDeckFactory deckFactory;

    public Game(IDeckFactory deckFactory, IEnumerable<IPlayer> players)
    {
        this.deckFactory = deckFactory;
        Players = players.ToList();
    }

    public IList<IPlayer> Players { get; protected set; }

    public abstract void NewGame();

    public abstract bool IsFinished();
}