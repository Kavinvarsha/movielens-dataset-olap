using MovieLensApp.Model;
using MovieLensApp.Controller;
using MovieLensApp.View;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        var movies = LoadMovies("u.item");
        var users = LoadUsers("u.user");
        var ratings = LoadRatings("u.data");

        var controller = new ReportController(movies, users, ratings);

        ConsoleView.ShowMessage("Generating reports WITHOUT threads...");
        controller.GenerateReportsWithoutThreads("Reports_WithoutThreads");

        ConsoleView.ShowMessage("Generating reports WITH threads (10K chunks)...");
        controller.GenerateReportsWithThreads("Reports_WithThreads");

        ConsoleView.ShowMessage("All reports generated successfully.");
    }

    static List<Movie> LoadMovies(string path)
    {
        var list = new List<Movie>();
        foreach (var line in File.ReadAllLines(path))
        {
            var parts = line.Split('|');
            var genres = parts.Skip(5)
                              .Select((x, idx) => (x, idx))
                              .Where(t => t.x == "1")
                              .Select(t => GetGenreName(t.idx))
                              .ToList();
            list.Add(new Movie { MovieId = int.Parse(parts[0]), Title = parts[1], Genres = genres });
        }
        return list;
    }

    static string GetGenreName(int index)
    {
        string[] genreNames = { "unknown", "Action", "Adventure", "Animation", "Children's", "Comedy", "Crime", "Documentary", "Drama", "Fantasy", "Film-Noir", "Horror", "Musical", "Mystery", "Romance", "Sci-Fi", "Thriller", "War", "Western" };
        return genreNames[index];
    }

    static List<User> LoadUsers(string path)
    {
        return File.ReadAllLines(path)
                   .Select(line => {
                       var parts = line.Split('|');
                       return new User { UserId = int.Parse(parts[0]), Age = int.Parse(parts[1]), Gender = parts[2] };
                   }).ToList();
    }

    static List<Rating> LoadRatings(string path)
    {
        return File.ReadAllLines(path)
                   .Select(line => {
                       var parts = line.Split('\t');
                       return new Rating { UserId = int.Parse(parts[0]), MovieId = int.Parse(parts[1]), Score = int.Parse(parts[2]) };
                   }).ToList();
    }
}
