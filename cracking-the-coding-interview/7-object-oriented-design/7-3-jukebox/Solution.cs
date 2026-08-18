public record Song(int Id, string Title, string Artist, byte[] Bytes, object Metadata);

public class AudioPlayer
{
    public Task Play(byte[] songBytes)
    {
        ArgumentNullException.ThrowIfNull(songBytes);

        throw new NotImplementedException();
    }
}

public class PaymentSystem
{
    public const int CostPerSongCents = 50;

    public int Pay(int centsPayed)
    {
        var songs = centsPayed / CostPerSongCents;
        if (songs >= 1)
        {
            CentsPayedTotal += centsPayed;
        }

        return songs;
    }

    public int CentsPayedTotal { get; private set; }

    public void Reset() => CentsPayedTotal = 0;
}

public class Jukebox
{
    private readonly AudioPlayer player;
    private readonly PaymentSystem paymentSystem;

    private readonly List<Song> songs;

    // A list of songs played recently to achieve the a semi-random order
    // when the same song is not played again and again.
    private readonly List<Song> recentlyPlayedSongs = new();

    public Jukebox(AudioPlayer player, PaymentSystem paymentSystem, IEnumerable<Song> songs)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(paymentSystem);
        ArgumentNullException.ThrowIfNull(songs);

        this.player = player;
        this.paymentSystem = paymentSystem;
        this.songs = songs.ToList();
    }

    // Play random songs. Amount depends on cents payed.
    public async Task PlaySongs(int centsPayed)
    {
        var songsCount = paymentSystem.Pay(centsPayed);
        if (songsCount == 0)
        {
            ReturnCentsPayed(centsPayed);
            return;
        }

        var songs = GetRandomSongs(songsCount);
        foreach (var song in songs)
        {
            await player.Play(song.Bytes);
            recentlyPlayedSongs.Add(song);
        }
    }

    // Play a concrete song.
    public async Task PlaySong(int centsPayed, string title)
    {
        var songsCount = paymentSystem.Pay(centsPayed);
        if (songsCount == 0)
        {
            ReturnCentsPayed(centsPayed);
            return;
        }

        var song = FindSong(title);
        if (song != null)
        {
            await player.Play(song.Bytes);
            recentlyPlayedSongs.Add(song);
        }
        else
        {
            ReturnCentsPayed(centsPayed);
            return;
        }
    }

    public void ReturnCentsPayed(int centsPayed)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Song> GetRandomSongs(int songsCount)
    {
        // Get random songs taking into account what played recently.
        throw new NotImplementedException();
    }

    public Song FindSong(string title)
    {
        throw new NotImplementedException();
    }
}