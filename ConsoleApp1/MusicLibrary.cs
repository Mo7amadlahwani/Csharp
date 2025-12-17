using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.DotNet.Classes.HW.MohamadLahwani
{
    public class MusicLibrary
    {
        public List<Playlist> Playlists { get; set; }

        public MusicLibrary()
        {
            Playlists = new List<Playlist>();
        }

        public MusicLibrary(List<Playlist> playlists)
        {
            Playlists = playlists ?? new List<Playlist>();
        }


        // Adds a playlist to the library

        public void AddPlaylist(Playlist p)
        {
            if (p == null)
            {
                throw new ArgumentNullException(nameof(p), "Playlist cannot be null.");
            }
            Playlists.Add(p);
        }

        // Retrieves a playlist by ID, returns null if not found
        public Playlist GetPlaylist(int id)
        {
            foreach (var playlist in Playlists)
            {
                if (playlist.Id == id)
                    return playlist;  
            }
            return null; 
        }
        public void RemovePlaylist(int id)
        {
            Playlist playlistToRemove = null;

            // Search for the playlist to remove
            foreach (var playlist in Playlists)
            {
                if (playlist.Id == id)
                {
                    playlistToRemove = playlist;
                    break;// Stop when found  
                }
            }

            if (playlistToRemove == null)
                throw new ArgumentException($"Playlist with ID {id} was not found.");

            Playlists.Remove(playlistToRemove);
        }
        // Returns a list of playlist names only (useful for UI or summaries)
        public List<string> GetPlaylistNames()
        {
            List<string> names = new List<string>();

            foreach (var playlist in Playlists)
            {
                names.Add(playlist.Name);// Extract only the name
            }

            return names;
        }



    }

}
