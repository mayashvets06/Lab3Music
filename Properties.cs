namespace Lab3Music.Models
{
    public class Medium
    {
        public string Name { get; }
        public Medium(string name) { Name = name; }
    }

    public class AccessLevel
    {
        public string Name { get; }
        public AccessLevel(string name) { Name = name; }
    }

    public class AgeRating
    {
        public string Code { get; }
        public AgeRating(string code) { Code = code; }
    }
}
