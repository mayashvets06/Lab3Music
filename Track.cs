using System;

namespace Lab3Music.Models
{
    public class Track : MediaItem
    {
        public string Artist { get; }
        public Duration Duration { get; }
        private Genre[] _genres = new Genre[0];

        // Полный конструктор 
        public Track(int number, string title, string artist, int durationSeconds, Medium medium, AccessLevel access, AgeRating ageRating)
            : base(number, title)
        {
            if (string.IsNullOrWhiteSpace(artist)) throw new ArgumentException("Исполнитель не может быть пустым.");
            // МУТАЦИЯ 2: Заменить duration > 3600 на duration > 3601
            if (durationSeconds < 1 || durationSeconds > 3600) throw new ArgumentException("Длительность от 1 до 3600.");
            // if (durationSeconds < 1 || durationSeconds > 3601) throw new ArgumentException("Длительность от 1 до 3601.");

            Artist = artist.Trim();
            Duration = new Duration(durationSeconds);
        }

        // Упрощенный конструктор (для удобства тестов)
        public Track(int number, string title, string artist, int durationSeconds)
            : this(number, title, artist, durationSeconds, new Medium("Digital"), new AccessLevel("Free"), new AgeRating("0+"))
        {
        }

        public void AddGenre(Genre genre)
        {
            if (genre == null) throw new ArgumentNullException(nameof(genre));
            var copy = new Genre[_genres.Length + 1];
            Array.Copy(_genres, copy, _genres.Length);
            copy[copy.Length - 1] = genre;
            _genres = copy;
        }

        public Genre[] GetGenres() => (Genre[])_genres.Clone();

        public override string GetDetails()
        {
            string genres = _genres.Length > 0 ? string.Join(", ", (object[])_genres) : "без жанра";
            return $"Трек '{Artist}', длительность {Duration}, жанры: {genres}";
        }
    }
}
