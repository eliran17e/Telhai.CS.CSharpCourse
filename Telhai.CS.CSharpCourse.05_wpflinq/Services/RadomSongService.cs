using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telhai.CS.CSharpCourse._05_wpflinq.Models;

namespace Telhai.CS.CSharpCourse._05_wpflinq.Services
{
    public class RandomSongService : ISongService
    {
        private static RandomSongService _instance;

        public static RandomSongService GetInstance()
        {
            if (_instance == null)
            {
                _instance = new RandomSongService();
            }

            return _instance;
        }

        private RandomSongService() { }

        // Data sources
        private readonly List<string> artists = new()
        {
            "The Beatles", "Elvis Presley", "Michael Jackson", "Madonna", "Queen",
            "Led Zeppelin", "Pink Floyd", "Bob Dylan", "The Rolling Stones", "U2"
        };

        private readonly List<string> titles = new()
        {
            "Imagine", "Bohemian Rhapsody", "Billie Jean", "Like a Prayer", "Hotel California",
            "Stairway to Heaven", "Hey Jude", "Smells Like Teen Spirit", "What's Going On", "I Will Always Love You"
        };

        public List<Song> GenerateSongs(int count)
        {
            List<Song> result = new();

            for (int i = 0; i < count; i++)
            {
                result.Add(new Song
                {
                    Artist = artists[Random.Shared.Next(artists.Count)],
                    Title = titles[Random.Shared.Next(titles.Count)],
                    Duration = Math.Round(Random.Shared.NextDouble() * 8 + 2, 2)
                    // Duration = 2.00–10.00 minutes
                });
            }

            return result;
        }
    }
}
