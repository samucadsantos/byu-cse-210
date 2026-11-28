using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Unboxing the TrailRunner X2 Shoes", "Gear Up Daily", 482);
        video1.AddComment(new Comment("Marina Lopes", "I bought these after watching and they are so comfortable."));
        video1.AddComment(new Comment("Derek Chan", "How do they hold up in the rain?"));
        video1.AddComment(new Comment("Priya Nair", "Great review, the sizing tip saved me a return."));
        videos.Add(video1);

        Video video2 = new Video("5 Easy Weeknight Dinners", "Kitchen With Tessa", 915);
        video2.AddComment(new Comment("Joao Ribeiro", "Which blender are you using at 3:20?"));
        video2.AddComment(new Comment("Hannah Whitfield", "Made the pasta tonight, the whole family loved it."));
        video2.AddComment(new Comment("Sam Okafor", "That non-stick pan looks amazing, link please!"));
        video2.AddComment(new Comment("Lucia Ferrari", "Recipe number four is my new favorite."));
        videos.Add(video2);

        Video video3 = new Video("My Minimal Desk Setup Tour", "Pixel and Pine", 648);
        video3.AddComment(new Comment("Ethan Brooks", "What keyboard is that? It sounds great."));
        video3.AddComment(new Comment("Aiko Tanaka", "The monitor arm is a game changer, I have the same one."));
        video3.AddComment(new Comment("Carlos Mendes", "Clean setup. Where is the desk lamp from?"));
        videos.Add(video3);

        Video video4 = new Video("Beginner Home Workout, No Equipment", "FitStart Studio", 1260);
        video4.AddComment(new Comment("Nora Jensen", "Day 10 of doing this every morning!"));
        video4.AddComment(new Comment("Tiago Almeida", "Is that the brand of yoga mat you recommended last month?"));
        video4.AddComment(new Comment("Grace Mbeki", "Tough but doable. Thanks for the modifications."));
        videos.Add(video4);

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }
    }
}
