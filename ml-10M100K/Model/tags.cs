namespace MovieLens10M.Model
{
    public class Tag
    {
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public string TagText { get; set; }
    }
}
