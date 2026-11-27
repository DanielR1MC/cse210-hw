using System;
using System.Collections.Generic;

public class Video
{
    private string _title;
    private string _channel;
    private int _lengthSeconds;
    private List<Comment> _comments = new List<Comment>();

    public Video(string title, string channel, int lengthSeconds)
    {
        _title = title;
        _channel = channel;
        _lengthSeconds = lengthSeconds;
    }

    public void AddComment(Comment newComment)
    {
        _comments.Add(newComment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }

    public void ShowDetails()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Author: {_channel}");
        Console.WriteLine($"Length: {_lengthSeconds} seconds");
        Console.WriteLine($"Comments: {GetCommentCount()}");

        foreach (Comment comment in _comments)
        {
            comment.ShowComment();
        }

        Console.WriteLine();
    }
}