
class Video
{
    
    private string _title;
    private string _author;
    private int _length;
    List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }

    public void DisplayVideoInfo(int commentCount = -1)
    {

        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length: {_length} seconds");
        Console.WriteLine("Comments:");

        if (commentCount > _comments.Count || commentCount < 0) 
            {
                commentCount = _comments.Count;
            }

        if (commentCount > 0)
        {

            for (int i = 0; i < commentCount; i++)
            {
                Console.WriteLine(_comments[i].DisplayableComment());
            }
        } else if (commentCount == 0)
        {
            Console.WriteLine("No comments to display.");
        }
    }

}