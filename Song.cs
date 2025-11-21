using System;

namespace PlayDemo
{
    public class Song : IPlayable
    {
        public string Title { get; }
        public string Artist { get; }

        public Song(string title, string artist)
        {
            Title = title;
            Artist = artist;
        }

        public void Play()
        {
            Console.WriteLine($"[Song] Playing '{Title}' by {Artist}");
        }

        public void Pause()
        {
            Console.WriteLine($"[Song] Paused '{Title}'");
        }
    }
}
