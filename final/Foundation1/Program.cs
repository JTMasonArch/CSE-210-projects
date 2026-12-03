using System;

class Program
{
    static void Main(string[] args)
    {
        
        List<Video> videos = new List<Video>();

        videos.Add(new Video("The Best Boss Fights in Gaming", "Author 1", 120));
        videos.Add(new Video("How to Write a Fantasy Novel", "Author 2", 180));
        videos.Add(new Video("How Good is the Newest Class?", "Author 3", 240));

        videos[0].AddComment(new Comment("User1", "This was an amazing video!"));
        videos[0].AddComment(new Comment("User2", "You're completely wrong. I can't believe you said this."));
        videos[0].AddComment(new Comment("User3", "You should add this boss fight to the list!"));

        videos[1].AddComment(new Comment("User4", "This was a very helpful video!"));
        videos[1].AddComment(new Comment("User5", "Well I did this differently and it worked for me."));
        videos[1].AddComment(new Comment("User6", "You forgot to mention the most important step"));

        videos[2].AddComment(new Comment("User7", "I think this class is overpowered."));
        videos[2].AddComment(new Comment("User8", "This class is overrated. It so lame."));
        videos[2].AddComment(new Comment("User9", "I'm happy with the new content but I'm hoping for a class with these abilities instead."));

        DisplayAllVideos(videos);

    }

    static void DisplayAllVideos(List<Video> videos)
    {
        Console.WriteLine("All Videos:");

        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
            Console.WriteLine();
        }
    }
}