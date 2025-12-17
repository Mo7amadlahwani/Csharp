using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Student Name: Mohamad Lahwani
// ID: 212773998
namespace Telhai.CS.CsharpCourse._05_WpfLinq.Models
{
    public class RandomSongService : ISongService
    {
        
        private static RandomSongService instance = null;
        public static RandomSongService Instance
        {
            get
            {
                if (instance == null)
                    instance = new RandomSongService();
                return instance;
            }
        }

        
        private RandomSongService() { }

        private readonly string[] Artists =
        {
            "Adele", "Ed Sheeran", "Eminem", "Taylor Swift", "Avicii",
            "Rihanna", "Drake", "Coldplay", "Beyoncé", "Imagine Dragons"
        };

        private readonly string[] Titles =
        {
            "Skyfall", "Hello", "Believer", "Fix You", "Halo",
            "Wonderwall", "Paradise", "Bad Blood", "Memories", "Wake Me Up"
        };

        private readonly Random rnd = new Random();

        
        public List<Song> GenerateSongs(int count)
        {
            List<Song> songs = new List<Song>();

            for (int i = 0; i < count; i++)
            {
                Song s = new Song
                {
                    Id = Guid.NewGuid(),
                    Artist = Artists[rnd.Next(Artists.Length)],
                    Title = Titles[rnd.Next(Titles.Length)],
                    Duration = Math.Round((rnd.NextDouble() * 8) + 2, 2)
                    
                };

                songs.Add(s);
            }

            return songs;
        }
    }
}
