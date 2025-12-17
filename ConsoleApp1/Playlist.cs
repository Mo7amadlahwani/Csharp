using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.DotNet.Classes.HW.MohamadLahwani
{
    public class Playlist
    {
        // Static counter used to generate unique playlist IDs
        private static int idCounter = 1;

        // Playlist ID (readonly from outside)
        private int id;

        // Playlist name (validated through the Name property)
        private string name;

        // List of songs belonging to this playlist
        private List<Song> songs;

        public int Id => id;
        public required string Name
        {
            get => name;
            set
            {
                // Ensures the name is long enough
                if (value.Length < 3)
                {
                    throw new ArgumentException("Name must be at least 2 characters long.");
                }
                name = value;
            }
        }
        public Playlist()
        {
            id = ++idCounter;
            songs = new List<Song>();
        }
        public Playlist(string name):this()
        {
            Name = name;
            
        }
        public Playlist(string name, List<Song> songs) : this(name) 
        {
            this.songs = songs ?? new List<Song>();

        }
        public void Print()
        {
            Console.WriteLine($"ID:        {id}");
            Console.WriteLine($"Name:      {Name}");
            Console.WriteLine($"Songs:     {songs.Count}");

            if (songs.Count == 0)
            {
                Console.WriteLine("No songs in this playlist.");
                return;
            }

            Console.WriteLine("Song List:");
            foreach (var song in songs)
            {
                Console.WriteLine(song.ToString());
            }
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"ID:    {id}");
            sb.AppendLine($"Name:  {Name}");
            sb.AppendLine($"Songs: {songs.Count}");

            foreach (var song in songs)
            {
                sb.AppendLine(song.ToString());
            }

            return sb.ToString();
        }
        public void AddSong(Song s)
        {
            if (s == null)
                throw new ArgumentException("Cannot add a null song to the playlist.");

            songs.Add(s);
        }
        public void RemoveSong(int songId)
        {
            Song songToRemove = null;

            // Find the song to remove
            foreach (var song in songs)
            {
                if (song.Id == songId)
                {
                    songToRemove = song;
                    break; 
                }
            }

            // If not found, throw an error
            if (songToRemove == null)
                throw new ArgumentException($"Song with ID {songId} was not found.");

            songs.Remove(songToRemove);
        }
        public Song FindSong(int songId)
        {
            foreach (var song in songs)
            {
                if (song.Id == songId)
                {
                    return song;
                }
            }
            throw new ArgumentException($"Song with ID {songId} not found.");
        }
        public double GetTotalDuration()
        {



            double totalDuration = 0;

            foreach (var song in songs)
            {
                totalDuration += song.Duration;
            }
            return totalDuration;
        }





    }
}
