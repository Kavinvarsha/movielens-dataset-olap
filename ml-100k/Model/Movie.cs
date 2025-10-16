namespace MovieLensApp.Model
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<string> Genres { get; set; } = new List<string>();
    }
}
