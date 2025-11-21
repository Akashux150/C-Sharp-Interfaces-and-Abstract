namespace PlayDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create instances
            IPlayable song1 = new Song("Lost in Code", "Akash ");
            IPlayable video1 = new Video("Intro to Interfaces", 120);

            // NEW: Add your Martin Garrix video
            IPlayable garrixVideo = new Video(
                "Martin Garrix drops at Redrocks",
                180,
                "https://youtu.be/lrXl-H0cJic?si=_DQqDpw2d7UGq5aW"
            );

            // Put into a collection of IPlayable
            List<IPlayable> playlist = new List<IPlayable> { song1, video1, garrixVideo };

            // Iterate and call Play / Pause — demonstrates same methods on different types
            foreach (var item in playlist)
            {
                item.Play();
                Thread.Sleep(600); // small pause to simulate time (optional)
                item.Pause();
                Console.WriteLine(); // blank line for readability
            }

            // Extra: you can still get type-specific info via casting
            if (playlist[0] is Song s)
            {
                Console.WriteLine($"First item is a Song with title '{s.Title}'");
            }
        }
    }
}





// This is the flow of this program running 
// Program.cs  →  IPlayable.cs  →  Song.cs and Video.cs  → back to Program.cs

//Program.cs starts
//Uses IPlayable.cs (interface)
//Creates Song(Song.cs)
//Creates Video(Video.cs)
//Calls Play() and Pause() on each(from Song.cs and Video.cs)
//Ends
