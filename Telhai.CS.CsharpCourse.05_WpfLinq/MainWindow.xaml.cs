using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telhai.CS.CsharpCourse._05_WpfLinq.Models;


// Student Name: Mohamad Lahwani
// ID: 212773998
namespace Telhai.CS.CsharpCourse._05_WpfLinq
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.songsListBox.SelectionChanged += SongsListBox_SelectionChanged;

        }
        // The main list containing all songs currently loaded
        private List<Song> loadedSongs = new List<Song>();
        // Flags for toggle sorting (ascending / descending)

        private bool sortDurationAscending = true;
        private bool sortTitleAscending = true;


       // Event: When a song is selected
        private void SongsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (songsListBox.Items.Count > 0)
            {
                this.Title = songsListBox.SelectedItem.ToString();
                lbl.Content = songsListBox.SelectedItem.ToString();
            }
        }

        
       // Load 50 Random Songs
        private void btn1_Click(object sender, RoutedEventArgs e)
        {

            loadedSongs = RandomSongService.Instance.GenerateSongs(50);
            songsListBox.ItemsSource = loadedSongs;
            lbl.Content = "Loaded 50 Random Songs";
        }


        // Delete Selected Song

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (songsListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a song to delete.");
                return;
            }

            Song selectedSong = (Song)songsListBox.SelectedItem;

            loadedSongs.Remove(selectedSong);
            // Refresh ListBox
            songsListBox.ItemsSource = null;
            songsListBox.ItemsSource = loadedSongs;

            lbl.Content = "Song deleted";
        }

        // Add a New Song via User Input

        private void btnAddSong_Click(object sender, RoutedEventArgs e)
        {
            string artist = txtArtist.Text.Trim();
            string title = txtTitle.Text.Trim();
            string durationText = txtDuration.Text.Trim();

            if (artist == "" || title == "" || durationText == "")
            {
                MessageBox.Show("All fields must be filled.");
                return;
            }

            if (!double.TryParse(durationText, out double duration))
            {
                MessageBox.Show("Duration must be a numeric value.");
                return;
            }

            if (duration < 1 || duration > 10)
            {
                MessageBox.Show("Duration must be between 1 and 10 minutes.");
                return;
            }

            Song newSong = new Song
            {
                Id = Guid.NewGuid(),
                Artist = artist,
                Title = title,
                Duration = duration
            };

            loadedSongs.Add(newSong);

            songsListBox.ItemsSource = null;
            songsListBox.ItemsSource = loadedSongs;

            lbl.Content = "Song Added Successfully!";

            txtArtist.Clear();
            txtTitle.Clear();
            txtDuration.Clear();
        }

        // Filter Songs (Duration 2–5 minutes)

        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            var filtered = loadedSongs
                .Where(s => s.Duration >= 2 && s.Duration <= 5)
                .OrderBy(s => s.Duration)
                .ToList();

            songsListBox.ItemsSource = filtered;

            lbl.Content = "Filtered songs (2–5 minutes)";
        }
        // Sort by Duration (ascending / descending)

        private void btnSort1_Click(object sender, RoutedEventArgs e)
        {
            if (loadedSongs.Count == 0)
                return;

            if (sortDurationAscending)
                songsListBox.ItemsSource = loadedSongs.OrderBy(s => s.Duration).ToList();
            else
                songsListBox.ItemsSource = loadedSongs.OrderByDescending(s => s.Duration).ToList();

            sortDurationAscending = !sortDurationAscending; 
        }
        // Sort by Title (ascending / descending)

        private void btnSort2_Click(object sender, RoutedEventArgs e)
        {
            if (loadedSongs.Count == 0)
                return;

            if (sortTitleAscending)
                songsListBox.ItemsSource = loadedSongs.OrderBy(s => s.Title).ToList();
            else
                songsListBox.ItemsSource = loadedSongs.OrderByDescending(s => s.Title).ToList();

            sortTitleAscending = !sortTitleAscending;
        }
        // Search Songs by Artist or Title (case insensitive)

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                songsListBox.ItemsSource = loadedSongs;
                return;
            }

            var results = loadedSongs
                .Where(s => s.Artist.ToLower().Contains(query) ||
                            s.Title.ToLower().Contains(query))
                .OrderBy(s => s.Title)
                .ToList();

            if (results.Count == 0)
            {
                MessageBox.Show("No songs found matching your search.");
                songsListBox.ItemsSource = loadedSongs; 
                return;
            }

            songsListBox.ItemsSource = results;
        }
        // Show Songs Shorter than 3 Minutes

        private void btnShortHits_Click(object sender, RoutedEventArgs e)
        {
            var shortHits = loadedSongs
                .Where(s => s.Duration < 3.0)
                .OrderBy(s => s.Title)
                .ToList();

            songsListBox.ItemsSource = shortHits;
        }
        // Show Statistics: Sum, Average, Longest Song

        private void btnStats_Click(object sender, RoutedEventArgs e)
        {
            if (loadedSongs.Count == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            double totalDuration = loadedSongs.Sum(s => s.Duration);

            double avgDuration = Math.Round(loadedSongs.Average(s => s.Duration), 2);

            var longest = loadedSongs
                .OrderByDescending(s => s.Duration)
                .First();

            string msg =
                $"Total Duration: {totalDuration} minutes\n" +
                $"Average Duration: {avgDuration} minutes\n" +
                $"Longest Song: {longest.Title} by {longest.Artist} ({longest.Duration} min)";

            MessageBox.Show(msg, "Statistics");
        }
        // Group Songs by Artist and Count

        private void btnGroup_Click(object sender, RoutedEventArgs e)
        {
            if (loadedSongs.Count == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            var groups = loadedSongs
                .GroupBy(s => s.Artist)
                .Select(g => $"{g.Key}: {g.Count()} songs")
                .ToList();

            string result = string.Join("\n", groups);

            MessageBox.Show(result, "Songs Grouped by Artist");
        }






    }
}