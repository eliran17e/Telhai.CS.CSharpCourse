using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Telhai.CS.CSharpCourse._05_wpflinq.Models;
using Telhai.CS.CSharpCourse._05_wpflinq.Services;

namespace Telhai.CS.CSharpCourse._05_wpflinq
{
    public partial class MainWindow : Window
    {
        private List<Song> songs = new List<Song>();

        public MainWindow()
        {
            InitializeComponent();
            this.songsListBox.SelectionChanged += SongsListBox_SelectionChanged;
        }

        // -------------------------------------------
        // LOAD SONGS (Random generator from service)
        // -------------------------------------------
        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            var service = RandomSongService.GetInstance();

            songs = service.GenerateSongs(50);  // load new random songs

            songsListBox.Items.Clear();
            foreach (var song in songs)
                songsListBox.Items.Add(song);
        }

        // -------------------------------------------
        // DELETE SELECTED SONG
        // -------------------------------------------
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (songsListBox.SelectedItem is Song selectedSong)
            {
                songs.Remove(selectedSong);
                songsListBox.Items.Remove(selectedSong);
            }
            else
            {
                MessageBox.Show("Please select a song to delete.");
            }
        }

        // -------------------------------------------
        // ADD NEW SONG (with validation)
        // -------------------------------------------
        private void btnAddSong_Click(object sender, RoutedEventArgs e)
        {
            string artist = txtArtist.Text.Trim();
            string title = txtTitle.Text.Trim();
            string durationText = txtDuration.Text.Trim();

            if (artist == "" || title == "")
            {
                MessageBox.Show("Artist and Title are required.");
                return;
            }

            if (!double.TryParse(durationText, out double duration) ||
                duration < 1 || duration > 10)
            {
                MessageBox.Show("Duration must be a number between 1 and 10.");
                return;
            }

            Song newSong = new Song
            {
                Artist = artist,
                Title = title,
                Duration = duration
            };

            songs.Add(newSong);
            songsListBox.Items.Add(newSong);

            MessageBox.Show("Song added!");

            // clear inputs
            txtArtist.Text = "";
            txtTitle.Text = "";
            txtDuration.Text = "";
        }

        // -------------------------------------------
        // SEARCH (Artist or Title, case-insensitive)
        // -------------------------------------------
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = txtSearch.Text.Trim().ToLower();

            var results = songs
                .Where(s =>
                    s.Artist.ToLower().Contains(query) ||
                    s.Title.ToLower().Contains(query))
                .ToList();

            songsListBox.Items.Clear();
            foreach (var s in results)
                songsListBox.Items.Add(s);
        }

        // -------------------------------------------
        // CLEAR SEARCH
        // -------------------------------------------
        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            songsListBox.Items.Clear();
            foreach (var song in songs)
                songsListBox.Items.Add(song);

            txtSearch.Text = "";
        }

        // -------------------------------------------
        // SORT BY DURATION
        // -------------------------------------------
        private void btnSortDuration_Click(object sender, RoutedEventArgs e)
        {
            var sorted = songs.OrderBy(s => s.Duration).ToList();

            songsListBox.Items.Clear();
            foreach (var s in sorted)
                songsListBox.Items.Add(s);
        }

        // -------------------------------------------
        // SHORT HITS (<3 minutes)
        // -------------------------------------------
        private void btnShortHits_Click(object sender, RoutedEventArgs e)
        {
            var shortSongs = songs.Where(s => s.Duration < 3).ToList();

            songsListBox.Items.Clear();
            foreach (var s in shortSongs)
                songsListBox.Items.Add(s);
        }

        // -------------------------------------------
        // GROUP BY ARTIST (MessageBox output)
        // -------------------------------------------
        private void btnGroupByArtist_Click(object sender, RoutedEventArgs e)
        {
            var groups = songs
                .GroupBy(s => s.Artist)
                .Select(g => $"{g.Key}: {g.Count()} songs")
                .ToList();

            MessageBox.Show(string.Join("\n", groups));
        }

        // -------------------------------------------
        // UPDATE TITLE + LABEL WHEN SELECTION CHANGES
        // -------------------------------------------
        private void SongsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (songsListBox.SelectedItem is Song selectedSong)
            {
                this.Title = selectedSong.ToString();
                lbl.Content = selectedSong.ToString();
            }
            else
            {
                this.Title = "No song selected";
                lbl.Content = "No song selected";
            }
        }
        private void btnStats_Click(object sender, RoutedEventArgs e)
        {
            if (songs.Count == 0)
            {
                MessageBox.Show("No songs available.");
                return;
            }

            double totalDuration = songs.Sum(s => s.Duration);

            double avgDuration = songs.Average(s => s.Duration);

            Song longestSong = songs.MaxBy(s => s.Duration);

            string msg =
                $"📌 LINQ Statistics\n\n" +
                $"• Total Duration: {totalDuration:F2} minutes\n" +
                $"• Average Duration: {avgDuration:F2} minutes\n" +
                $"• Longest Song: {longestSong.Title} by {longestSong.Artist} ({longestSong.Duration:F2} min)";

            MessageBox.Show(msg);
        }

    }
}
