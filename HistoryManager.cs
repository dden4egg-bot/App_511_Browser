using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BrowserApp
{
    public class HistoryManager
    {
        private readonly string _filePath;
        private List<HistoryItem> _history;

        public HistoryManager(string filePath = "browser_history.json")
        {
            _filePath = filePath;
            Load();
        }

        public List<HistoryItem> GetAll() => _history.ToList();

        public void Add(string url, string title)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            if (_history.Count > 0 && _history.Last().Url == url) return;

            _history.Add(new HistoryItem { Url = url, Title = title });
            Save();
        }

        public void Remove(string url)
        {
            var item = _history.FirstOrDefault(h => h.Url == url);
            if (item != null)
            {
                _history.Remove(item);
                Save();
            }
        }

        public void Clear()
        {
            _history.Clear();
            Save();
        }

        private void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(_history, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex) { Console.WriteLine("Error saving history: " + ex.Message); }
        }

        private void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    _history = JsonSerializer.Deserialize<List<HistoryItem>>(json) ?? new List<HistoryItem>();
                }
                else _history = new List<HistoryItem>();
            }
            catch { _history = new List<HistoryItem>(); }
        }
    }
}