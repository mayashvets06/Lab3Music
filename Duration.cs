using System;

namespace Lab3Music.Models
{
    public sealed class Duration
    {
        public int TotalSeconds { get; }
        public Duration(int seconds)
        {
            if (seconds < 0) throw new ArgumentException("Длительность не может быть отрицательной.");
            TotalSeconds = seconds;
        }
        public override string ToString() => $"{TotalSeconds / 60}:{TotalSeconds % 60:D2}";
    }
}
