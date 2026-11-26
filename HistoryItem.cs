using System;

namespace BrowserApp
{
    public class HistoryItem
    {
        public string Url { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime VisitTime { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{VisitTime:HH:mm} | {Title}";
        }
    }
}