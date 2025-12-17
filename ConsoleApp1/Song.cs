using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.DotNet.Classes.HW.MohamadLahwani
{
    // Enumeration representing different music genres

    public enum Genre
    {
        Pop, Rock, Jazz, Classical, HipHop, Electronic, Other
    }
    public class Song
    {
        // Static counter used to auto-generate unique song IDs
        private static int idCounter = 1;

        private int id;
        private string title;
        private string artist;
        private int year;
        private double duration;
        Genre genre;
          
       public Song()
        {
            id = ++idCounter;
        }
        public Song(string title, string artist, int year, double duration, Genre genre)
        {
            id = ++idCounter;      
            Title = title;
            Artist = artist;
            Year = year;
            Duration = duration;
            Genre = genre;
            
        }
        // Public read-only ID property
        public int Id => id;

        public required string Title
        {
            get => title;
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Title is required and cannot be null.");
                }

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Title cannot be empty or whitespace.");
                }

                if (value.Length < 2)
                {
                    throw new ArgumentException("Title must be at least 2 characters long.");
                }
                title = value;
            }

        }
        public required string Artist 
        {
            get => artist;
            set
            {
                if (value == null)
                    throw new ArgumentException("Artist is required and cannot be null.");
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Artist cannot be empty or whitespace.");
                artist = value;
            }
        }
        public int Year
        {
            get => year;
            set {
                if (value < 1900 || value > 2025)
                    throw new ArgumentOutOfRangeException(nameof(year),"Year must be between 1900 and 2025.");
                year = value;
            }

        }
        public double Duration
        {
            get => duration;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Duration must be greater than 0 seconds.");
                }

                if (value > 20) 
                {
                    throw new ArgumentException("Duration cannot exceed 20 minutes (1200 seconds).");
                }
                duration = value;
            }
        }
        public Genre Genre
        {
            get => genre;
            set
            {
                if (!Enum.IsDefined(typeof(Genre), value))
                {
                    throw new ArgumentException("Invalid genre value.");
                }
                genre = value;
            }
        }
        public void Print()
        {
            Console.WriteLine("----- Song Details -----");
            Console.WriteLine($"ID:        {id}");
            Console.WriteLine($"Title:     {title}");
            Console.WriteLine($"Artist:    {artist}");
            Console.WriteLine($"Year:      {year}");
            Console.WriteLine($"Duration:  {duration} minutes");
            Console.WriteLine($"Genre:     {genre}");
            Console.WriteLine("------------------------");
        }

        public override string ToString()
        {
            return
                $"ID: {id}\n" +
                $"Title: {title}\n" +
                $"Artist: {artist}\n" +
                $"Year: {year}\n" +
                $"Duration: {duration} minutes\n" +
                $"Genre: {genre}";
        }
    }
}