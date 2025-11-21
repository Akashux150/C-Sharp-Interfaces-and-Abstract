using System;

namespace PlayDemo
{
    public class Video : IPlayable
    {
        public string Title { get; }
        public int DurationSeconds { get; }
        public string Url { get; }

        // Constructor WITH URL
        public Video(string title, int durationSeconds, string url)
        {
            Title = title;
            DurationSeconds = durationSeconds;
            Url = url;
        }

        // Constructor WITHOUT URL (DEFAULT URL)
        public Video(string title, int durationSeconds)
        {
            Title = title;
            DurationSeconds = durationSeconds;
            Url = "URL not provided";   // default value
        }

        public void Play()
        {
            Console.WriteLine($"[Video] Playing '{Title}' ({DurationSeconds}s)");
            Console.WriteLine($"Watch here: {Url}");
        }

        public void Pause()
        {
            Console.WriteLine($"[Video] Paused '{Title}'");
        }
    }
}
