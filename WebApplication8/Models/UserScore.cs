namespace WebApplication8.Models
{
    public class UserScore
    {
        public string Name { get; set; }
        public int Score { get; set; }

        public static List<UserScore> SampleData() => new List<UserScore>
        {
            new UserScore { Name = "Alice", Score = 980 },
            new UserScore { Name = "Bob", Score = 1230 },
            new UserScore { Name = "Eve", Score = 1110 },
            new UserScore { Name = "Tom", Score = 1010 },
            new UserScore { Name = "Sam", Score = 870 },
            new UserScore { Name = "Kate", Score = 1500 },
            new UserScore { Name = "Mia", Score = 1320 },
            new UserScore { Name = "Leo", Score = 1190 },
            new UserScore { Name = "Nina", Score = 900 },
            new UserScore { Name = "Max", Score = 990 },
            new UserScore { Name = "Ira", Score = 1400 },
            new UserScore { Name = "Dan", Score = 1280 }
        };
    }
}
