namespace Fitness.Api.Models
{
    public class Workout
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public int Duration { get; set; } // minutes
        public DateTime Date { get; set; }
    }
}
