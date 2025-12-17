using Telhai.DotNet.Classes.HW.MohamadLahwani;

internal class Program
{
    static MusicLibrary library = new MusicLibrary();
    static List<Song> allSongs = new List<Song>();

    public static void Main(string[] args)
    {
        // ===== SONGS =====
        Song s1 = new Song("Hello", "Adele", 2015, 4.5, Genre.Pop)
        {
            Title = "Hello",
            Artist = "Adele"
        };

        Song s2 = new Song()
        {
            Title = "Lose Control",
            Artist = "Teddy Swims",
            Year = 2023,
            Duration = 4.25,
            Genre = Genre.HipHop
        };

        Song s3 = new Song("Faded", "Alan Walker", 2016, 3.3, Genre.Electronic)
        {
            Title = "Faded",
            Artist = "Alan Walker"
        };

        allSongs.Add(s1);
        allSongs.Add(s2);
        allSongs.Add(s3);

        // ===== PLAYLISTS =====
        Playlist p1 = new Playlist { Name = "Relaxing Playlist" };
        Playlist p2 = new Playlist { Name = "Chill Mix" };
        p2.AddSong(s2);
        p2.AddSong(s3);

        Playlist p3 = new Playlist { Name = "My Favorite" };
        p3.AddSong(s1);

        Playlist p4 = new Playlist { Name = "Electronic Only" };
        p4.AddSong(s3);

        library.AddPlaylist(p1);
        library.AddPlaylist(p2);
        library.AddPlaylist(p3);
        library.AddPlaylist(p4);

        RunExceptionTests();

        RunMenu();
    }


    static void RunMenu()
    {
        int choice = -1;

        while (choice != 0)
        {
            PrintMenu();
            Console.Write("Enter choice: ");
            int.TryParse(Console.ReadLine(), out choice);

            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case 1: CreatePlaylist(); break;
                    case 2: CreateSong(); break;
                    case 3: AddSongToPlaylist(); break;
                    case 4: ShowSongsInPlaylist(); break;
                    case 5: RemoveSongFromPlaylist(); break;
                    case 6: ShowAllPlaylists(); break;
                    case 7: ShowSongsByGenre(); break;
                    case 8: RemovePlaylist(); break;
                    case 0:
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\n-------------------------------------------------\n");
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("=== MUSIC LIBRARY MENU - By Mohamad Lahwani (212773998 ) ===");
        Console.WriteLine("1. Create new playlist");
        Console.WriteLine("2. Create new song");
        Console.WriteLine("3. Add a song to a playlist");
        Console.WriteLine("4. Show all songs in playlist");
        Console.WriteLine("5. Remove song from playlist");
        Console.WriteLine("6. Show all playlists");
        Console.WriteLine("7. Show songs by genre");
        Console.WriteLine("8. Delete playlist");
        Console.WriteLine("0. Exit\n");
    }

    // =======================================================
    //                       MENU ACTIONS
    // =======================================================

    static void CreatePlaylist()
    {
        Console.Write("Enter playlist name: ");
        string name = Console.ReadLine();

        Playlist p = new Playlist { Name = name };
        library.AddPlaylist(p);

        Console.WriteLine($"✔ Playlist '{name}' created! (ID: {p.Id})");
    }

    static void CreateSong()
    {
        Console.Write("Song title: ");
        string title = Console.ReadLine();

        Console.Write("Artist: ");
        string artist = Console.ReadLine();

        Console.Write("Year: ");
        int year = int.Parse(Console.ReadLine());

        Console.Write("Duration: ");
        double duration = double.Parse(Console.ReadLine());

        Console.WriteLine("Choose Genre:");
        foreach (Genre g in Enum.GetValues(typeof(Genre)))
            Console.WriteLine($"{(int)g} - {g}");

        Genre genre = (Genre)int.Parse(Console.ReadLine());

        Song s = new Song()
        {
            Title = title,
            Artist = artist,
            Year = year,
            Duration = duration,
            Genre = genre
        };

        allSongs.Add(s);

        Console.WriteLine($" Song created! [ID {s.Id}] {s.Title} - {s.Artist}");
    }

    static void AddSongToPlaylist()
    {
        Console.Write("Playlist ID: ");
        int playlistId = int.Parse(Console.ReadLine());

        Playlist playlist = library.GetPlaylist(playlistId);
        if (playlist == null)
        {
            Console.WriteLine(" Playlist not found.");
            return;
        }

        Console.Write("Song ID: ");
        int songId = int.Parse(Console.ReadLine());

        Song found = allSongs.FirstOrDefault(s => s.Id == songId);
        if (found == null)
        {
            Console.WriteLine(" Song not found.");
            return;
        }

        playlist.AddSong(found);
        Console.WriteLine($" Song '{found.Title}' added to playlist '{playlist.Name}'.");
    }

    static void ShowSongsInPlaylist()
    {
        Console.Write("Playlist ID: ");
        int id = int.Parse(Console.ReadLine());

        Playlist p = library.GetPlaylist(id);
        if (p == null)
        {
            Console.WriteLine(" Playlist not found.");
            return;
        }

        p.Print();
    }

    static void RemoveSongFromPlaylist()
    {
        Console.Write("Playlist ID: ");
        int playlistId = int.Parse(Console.ReadLine());

        Playlist playlist = library.GetPlaylist(playlistId);
        if (playlist == null)
        {
            Console.WriteLine(" Playlist not found.");
            return;
        }

        Console.Write("Song ID to remove: ");
        int songId = int.Parse(Console.ReadLine());

        playlist.RemoveSong(songId);
        Console.WriteLine(" Song removed.");
    }

    static void ShowAllPlaylists()
    {
        Console.WriteLine("=== All Playlists ===");
        foreach (var p in library.Playlists)
            Console.WriteLine($"[{p.Id}] {p.Name}");
    }

    static void ShowSongsByGenre()
    {
        Console.Write("Playlist ID: ");
        int id = int.Parse(Console.ReadLine());

        Playlist playlist = library.GetPlaylist(id);

        if (playlist == null)
        {
            Console.WriteLine("Playlist not found.");
            return;
        }

        Console.WriteLine("Choose Genre:");
        foreach (Genre g in Enum.GetValues(typeof(Genre)))
            Console.WriteLine($"{(int)g} - {g}");

        Genre genre = (Genre)int.Parse(Console.ReadLine());

        // ⭐ Use reflection to get private "songs" list
        var songsField = typeof(Playlist).GetField("songs",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);

        var songs = (List<Song>)songsField.GetValue(playlist);

        Console.WriteLine($"\nSongs with genre {genre}:");

        bool found = false;

        foreach (var song in songs)
        {
            if (song.Genre == genre)
            {
                Console.WriteLine(song.ToString());
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("No songs found in this genre.");
    }

    static void RemovePlaylist()
    {
        Console.Write("Playlist ID to remove: ");
        int id = int.Parse(Console.ReadLine());

        library.RemovePlaylist(id);
        Console.WriteLine(" Playlist removed.");
    }
    static void Test(Action action, string testName)
    {
        try
        {
            action();
            Console.WriteLine($"{testName}:  No exception thrown (Unexpected)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{testName}:  Exception → {ex.Message}");
        }
    }
    static void RunExceptionTests()
    {
        Console.WriteLine("===== SONG EXCEPTION TESTS =====");

        // ===== TITLE TESTS =====
        Test(() => new Song { 
            Title = null,
            Artist = "A", 
            Year = 2000,
            Duration = 5,
            Genre = Genre.Pop }
             , "Title null");
        Test(() => new Song { Title = "",
            Artist = "A", 
            Year = 2000,
            Duration = 5,
            Genre = Genre.Pop }
           , "Title empty");
        Test(() => new Song { Title = "A",
            Artist = "A",
            Year = 2000,
            Duration = 5,
            Genre = Genre.Pop },
            "Title too short");

        // ===== ARTIST TESTS =====
        Test(() => new Song { Artist = null,
            Title = "OK", 
            Year = 2000,
            Duration = 5,
            Genre = Genre.Pop },
            "Artist null");
        Test(() => new Song { Artist = "",
            Title = "OK",
            Year = 2000,
            Duration = 5,
            Genre = Genre.Pop },
            "Artist empty");

        // ===== YEAR TESTS =====
        Test(() => new Song 
            { 
            Year = 1800,
            Title = "OK",
            Artist = "OK",
            Duration = 5,
            Genre = Genre.Pop },
            "Year too small");
        Test(() => new Song
            {
            Year = 3000,
            Title = "OK",
            Artist = "OK",
            Duration = 5,
            Genre = Genre.Pop },
            "Year too large");

        // ===== DURATION TESTS =====
        Test(() => new Song 
           { 
            Duration = -5,
            Title = "OK",
            Artist = "OK",
            Year = 2000,
            Genre = Genre.Pop }, 
            "Duration negative");
        Test(() => new Song 
            {
            Duration = 25,
            Title = "OK",
            Artist = "OK",
            Year = 2000,
            Genre = Genre.Pop },
            "Duration too long");

        // ===== GENRE TEST =====
        Test(() => new Song { 
            Genre = (Genre)999,
            Title = "OK", 
            Artist = "OK",
            Year = 2000,
            Duration = 5 },
            "Invalid genre");


        Console.WriteLine("\n===== PLAYLIST EXCEPTION TESTS =====");

        // ===== PLAYLIST NAME =====
        Test(() => new Playlist { Name = "" }, "Playlist name empty");
        Test(() => new Playlist { Name = "Hi" }, "Playlist name too short");

        // ===== ADD SONG NULL =====
        Playlist p = new Playlist { Name = "My Playlist "};
        Test(() => p.AddSong(null), "AddSong null");

        // ===== REMOVE SONG NOT FOUND =====
        Test(() => p.RemoveSong(999), "RemoveSong missing");

        // ===== FIND SONG NOT FOUND =====
        Test(() => p.FindSong(555), "FindSong missing");


        Console.WriteLine("\n===== MUSIC LIBRARY EXCEPTION TESTS =====");

        MusicLibrary lib = new MusicLibrary();

        // ===== ADD PLAYLIST NULL =====
        Test(() => lib.AddPlaylist(null), "AddPlaylist null");

        // ===== REMOVE PLAYLIST NOT FOUND =====
        Test(() => lib.RemovePlaylist(999), "RemovePlaylist missing");


        Console.WriteLine("\n===== ALL TESTS COMPLETED =====");
    }




}