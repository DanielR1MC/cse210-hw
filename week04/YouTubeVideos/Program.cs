using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> myVideos = new List<Video>();

        Video v1 = new Video("How to Make Better Coffee at Home", "MorningBrewLab", 540);
        v1.AddComment(new Comment("alex_marin", "Tried this this morning and it actually tasted way smoother."));
        v1.AddComment(new Comment("sam99", "What grind size do you use for this?"));
        v1.AddComment(new Comment("claire_b", "Simple and straight to the point."));
        myVideos.Add(v1);

        Video v2 = new Video("Learning C# Without Overthinking It", "CodeWithSam", 780);
        v2.AddComment(new Comment("dev_nate", "This made classes click for me."));
        v2.AddComment(new Comment("xXPedroXx", "Glad you kept it short."));
        v2.AddComment(new Comment("omar_t", "Subbed after the second example."));
        v2.AddComment(new Comment("daniel_r", "Very easy to follow along."));
        myVideos.Add(v2);

        Video v3 = new Video("Desk Setup Tour After 2 Years", "MinimalDesk", 420);
        v3.AddComment(new Comment("leo_m", "That monitor arm looks super clean."));
        v3.AddComment(new Comment("zoe_w", "How do you hide all the cables under there?"));
        v3.AddComment(new Comment("ryan_d", "Nice and calm video."));
        myVideos.Add(v3);

        foreach (Video vid in myVideos)
        {
            vid.ShowDetails();
        }
    }
}