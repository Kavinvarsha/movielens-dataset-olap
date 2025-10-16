using MovieLensApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace MovieLensApp.Controller
{
    public class ReportController
    {
        private List<Movie> Movies;
        private List<User> Users;
        private List<Rating> Ratings;
        private const int ChunkSize = 10000;

        public ReportController(List<Movie> movies, List<User> users, List<Rating> ratings)
        {
            Movies = movies;
            Users = users;
            Ratings = ratings;
        }

        // Without Threads
        public void GenerateReportsWithoutThreads(string folderPath)
        {
            Directory.CreateDirectory(folderPath);
            var start = DateTime.Now;

            GenerateTop10Overall(Path.Combine(folderPath, "Top10Movies.csv"));
            GenerateTop10ByGender("M", Path.Combine(folderPath, "Top10Male.csv"));
            GenerateTop10ByGender("F", Path.Combine(folderPath, "Top10Female.csv"));
            GenerateTop10ByGenre("Action", Path.Combine(folderPath, "Top10Action.csv"));
            GenerateTop10ByGenre("Drama", Path.Combine(folderPath, "Top10Drama.csv"));
            GenerateTop10ByGenre("Comedy", Path.Combine(folderPath, "Top10Comedy.csv"));
            GenerateTop10ByGenre("Fantasy", Path.Combine(folderPath, "Top10Fantasy.csv"));
            GenerateTop10ByAgeGroup("<18", Path.Combine(folderPath, "Top10Age_Under18.csv"));
            GenerateTop10ByAgeGroup("18-30", Path.Combine(folderPath, "Top10Age_18_30.csv"));
            GenerateTop10ByAgeGroup(">30", Path.Combine(folderPath, "Top10Age_30Plus.csv"));

            Console.WriteLine("Without Threads Time: " + (DateTime.Now - start).TotalSeconds + " sec");
        }

        // With Threads (10K chunks)
        public void GenerateReportsWithThreads(string folderPath)
        {
            Directory.CreateDirectory(folderPath);
            var start = DateTime.Now;

            // Split ratings into chunks
            var ratingChunks = new List<List<Rating>>();
            for (int i = 0; i < Ratings.Count; i += ChunkSize)
                ratingChunks.Add(Ratings.Skip(i).Take(ChunkSize).ToList());

            var threads = new List<Thread>();

            threads.Add(new Thread(() => GenerateTop10OverallThreaded(ratingChunks, Path.Combine(folderPath, "Top10Movies.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByGenderThreaded(ratingChunks, "M", Path.Combine(folderPath, "Top10Male.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByGenderThreaded(ratingChunks, "F", Path.Combine(folderPath, "Top10Female.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Action", Path.Combine(folderPath, "Top10Action.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Drama", Path.Combine(folderPath, "Top10Drama.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Comedy", Path.Combine(folderPath, "Top10Comedy.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Fantasy", Path.Combine(folderPath, "Top10Fantasy.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByAgeGroupThreaded(ratingChunks, "<18", Path.Combine(folderPath, "Top10Age_Under18.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByAgeGroupThreaded(ratingChunks, "18-30", Path.Combine(folderPath, "Top10Age_18_30.csv"))));
            threads.Add(new Thread(() => GenerateTop10ByAgeGroupThreaded(ratingChunks, ">30", Path.Combine(folderPath, "Top10Age_30Plus.csv"))));

            foreach (var t in threads) t.Start();
            foreach (var t in threads) t.Join();

            Console.WriteLine("With Threads Time: " + (DateTime.Now - start).TotalSeconds + " sec");
        }

        // ===== Methods for reports =====
        private void GenerateTop10Overall(string path)
        {
            var result = Ratings.GroupBy(r => r.MovieId)
                                .Select(g => new { MovieId = g.Key, Avg = g.Average(x => x.Score) })
                                .OrderByDescending(x => x.Avg)
                                .Take(10)
                                .Select(x => $"{Movies.First(m => m.MovieId == x.MovieId).Title},{x.Avg}");
            File.WriteAllLines(path, result);
        }

        private void GenerateTop10ByGender(string gender, string path)
        {
            var filtered = Ratings.Join(Users.Where(u => u.Gender == gender),
                                        r => r.UserId,
                                        u => u.UserId,
                                        (r, u) => r);
            var result = filtered.GroupBy(r => r.MovieId)
                                 .Select(g => new { MovieId = g.Key, Avg = g.Average(x => x.Score) })
                                 .OrderByDescending(x => x.Avg)
                                 .Take(10)
                                 .Select(x => $"{Movies.First(m => m.MovieId == x.MovieId).Title},{x.Avg}");
            File.WriteAllLines(path, result);
        }

        private void GenerateTop10ByGenre(string genre, string path)
        {
            var genreIds = Movies.Where(m => m.Genres.Contains(genre)).Select(m => m.MovieId).ToHashSet();
            var result = Ratings.Where(r => genreIds.Contains(r.MovieId))
                                .GroupBy(r => r.MovieId)
                                .Select(g => new { MovieId = g.Key, Avg = g.Average(x => x.Score) })
                                .OrderByDescending(x => x.Avg)
                                .Take(10)
                                .Select(x => $"{Movies.First(m => m.MovieId == x.MovieId).Title},{x.Avg}");
            File.WriteAllLines(path, result);
        }

        private void GenerateTop10ByAgeGroup(string ageGroup, string path)
        {
            IEnumerable<Rating> filtered = ageGroup switch
            {
                "<18" => Ratings.Join(Users.Where(u => u.Age < 18), r => r.UserId, u => u.UserId, (r, u) => r),
                "18-30" => Ratings.Join(Users.Where(u => u.Age >= 18 && u.Age <= 30), r => r.UserId, u => u.UserId, (r, u) => r),
                ">30" => Ratings.Join(Users.Where(u => u.Age > 30), r => r.UserId, u => u.UserId, (r, u) => r),
                _ => Ratings
            };
            var result = filtered.GroupBy(r => r.MovieId)
                                 .Select(g => new { MovieId = g.Key, Avg = g.Average(x => x.Score) })
                                 .OrderByDescending(x => x.Avg)
                                 .Take(10)
                                 .Select(x => $"{Movies.First(m => m.MovieId == x.MovieId).Title},{x.Avg}");
            File.WriteAllLines(path, result);
        }

        // ===== Threaded versions (aggregate partials) =====
        private void GenerateTop10OverallThreaded(List<List<Rating>> chunks, string path)
        {
            var partialResults = new List<(int MovieId, double Avg)>();
            foreach (var chunk in chunks)
            {
                partialResults.AddRange(chunk.GroupBy(r => r.MovieId)
                                             .Select(g => (g.Key, g.Average(x => x.Score))));
            }
            var finalTop10 = partialResults.GroupBy(x => x.MovieId)
                                           .Select(g => (g.Key, g.Average(x => x.Avg)))
                                           .OrderByDescending(x => x.Item2)
                                           .Take(10)
                                           .Select(x => $"{Movies.First(m => m.MovieId == x.Key).Title},{x.Item2}");
            File.WriteAllLines(path, finalTop10);
        }

        private void GenerateTop10ByGenderThreaded(List<List<Rating>> chunks, string gender, string path)
        {
            var userSet = Users.Where(u => u.Gender == gender).Select(u => u.UserId).ToHashSet();
            var partialResults = new List<(int MovieId, double Avg)>();
            foreach (var chunk in chunks)
            {
                partialResults.AddRange(chunk.Where(r => userSet.Contains(r.UserId))
                                             .GroupBy(r => r.MovieId)
                                             .Select(g => (g.Key, g.Average(x => x.Score))));
            }
            var finalTop10 = partialResults.GroupBy(x => x.MovieId)
                                           .Select(g => (g.Key, g.Average(x => x.Avg)))
                                           .OrderByDescending(x => x.Item2)
                                           .Take(10)
                                           .Select(x => $"{Movies.First(m => m.MovieId == x.Key).Title},{x.Item2}");
            File.WriteAllLines(path, finalTop10);
        }

        private void GenerateTop10ByGenreThreaded(List<List<Rating>> chunks, string genre, string path)
        {
            var genreIds = Movies.Where(m => m.Genres.Contains(genre)).Select(m => m.MovieId).ToHashSet();
            var partialResults = new List<(int MovieId, double Avg)>();
            foreach (var chunk in chunks)
            {
                partialResults.AddRange(chunk.Where(r => genreIds.Contains(r.MovieId))
                                             .GroupBy(r => r.MovieId)
                                             .Select(g => (g.Key, g.Average(x => x.Score))));
            }
            var finalTop10 = partialResults.GroupBy(x => x.MovieId)
                                           .Select(g => (g.Key, g.Average(x => x.Avg)))
                                           .OrderByDescending(x => x.Item2)
                                           .Take(10)
                                           .Select(x => $"{Movies.First(m => m.MovieId == x.Key).Title},{x.Item2}");
            File.WriteAllLines(path, finalTop10);
        }

        private void GenerateTop10ByAgeGroupThreaded(List<List<Rating>> chunks, string ageGroup, string path)
        {
            IEnumerable<int> filteredUsers = ageGroup switch
            {
                "<18" => Users.Where(u => u.Age < 18).Select(u => u.UserId),
                "18-30" => Users.Where(u => u.Age >= 18 && u.Age <= 30).Select(u => u.UserId),
                ">30" => Users.Where(u => u.Age > 30).Select(u => u.UserId),
                _ => Users.Select(u => u.UserId)
            };
            var userSet = new HashSet<int>(filteredUsers);
            var partialResults = new List<(int MovieId, double Avg)>();
            foreach (var chunk in chunks)
            {
                partialResults.AddRange(chunk.Where(r => userSet.Contains(r.UserId))
                                             .GroupBy(r => r.MovieId)
                                             .Select(g => (g.Key, g.Average(x => x.Score))));
            }
            var finalTop10 = partialResults.GroupBy(x => x.MovieId)
                                           .Select(g => (g.Key, g.Average(x => x.Avg)))
                                           .OrderByDescending(x => x.Item2)
                                           .Take(10)
                                           .Select(x => $"{Movies.First(m => m.MovieId == x.Key).Title},{x.Item2}");
            File.WriteAllLines(path, finalTop10);
        }
    }
}
