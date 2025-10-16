namespace MovieLensApp.Model
{
	public class Rating
	{
		public int UserId { get; set; }
		public int MovieId { get; set; }
		public int Score { get; set; }
	}
}
