namespace MovieLens10M.Model
{
    public class Report
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
    }
}