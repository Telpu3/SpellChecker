using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SpellCheckerLib
{
    public class SpellCheckerEngine
    {
        private HashSet<string> dictionarySet = new HashSet<string>();
        private HashSet<string> userDictionary = new HashSet<string>();

        public void LoadDictionary(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException($"Файл словаря не найден: {filePath}");

            foreach (var line in File.ReadLines(filePath, Encoding.UTF8))
            {
                var word = line.Trim().ToLower();
                if (string.IsNullOrEmpty(word)) continue;
                if (!Regex.IsMatch(word, @"^[а-яё]+$")) continue;
                dictionarySet.Add(word);
            }
        }

        public void AddUserWord(string word)
        {
            word = word.Trim().ToLower();
            if (!string.IsNullOrEmpty(word) && Regex.IsMatch(word, @"^[а-яё]+$"))
            {
                userDictionary.Add(word);
            }
        }

        public List<SpellError> CheckText(string text)
        {
            var errors = new List<SpellError>();
            if (string.IsNullOrEmpty(text)) return errors;

            var matches = Regex.Matches(text, @"[а-яё]+", RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                string word = match.Value.ToLower();
                if (dictionarySet.Contains(word) || userDictionary.Contains(word))
                    continue;

                var suggestions = FindSuggestions(word, maxDistance: 2, maxResults: 5);

                errors.Add(new SpellError
                {
                    Word = word,
                    Index = match.Index,
                    Length = match.Length,
                    Suggestions = suggestions
                });
            }
            return errors;
        }

        private List<Suggestion> FindSuggestions(string word, int maxDistance, int maxResults)
        {
            var candidates = new List<Suggestion>();
            var allWords = dictionarySet.Union(userDictionary);

            foreach (var dictWord in allWords)
            {
                if (Math.Abs(dictWord.Length - word.Length) > maxDistance)
                    continue;

                int distance = useDamerau
                        ? DamerauLevenshteinDistance(word, dictWord)
                        : LevenshteinDistance(word, dictWord);
                if (distance <= maxDistance)
                {
                    candidates.Add(new Suggestion
                    {
                        Word = dictWord,
                        Distance = distance
                    });
                }
            }

            return candidates
                .OrderBy(c => c.Distance)
                .ThenBy(c => c.Word)
                .Take(maxResults)
                .ToList();
        }

        public Stats GetStats(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new Stats { TotalWords = 0, ErrorCount = 0, CorrectPercent = 0 };

            var matches = Regex.Matches(text, @"[а-яё]+", RegexOptions.IgnoreCase);
            int totalWords = matches.Count;
            int errorCount = CheckText(text).Count;
            int correctPercent = totalWords == 0 ? 0 : (totalWords - errorCount) * 100 / totalWords;

            return new Stats
            {
                TotalWords = totalWords,
                ErrorCount = errorCount,
                CorrectPercent = correctPercent
            };
        }

        public static int LevenshteinDistance(string s, string t)
        {
            if (string.IsNullOrEmpty(s)) return t?.Length ?? 0;
            if (string.IsNullOrEmpty(t)) return s.Length;

            int n = s.Length;
            int m = t.Length;
            int[,] d = new int[n + 1, m + 1];

            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = (s[i - 1] == t[j - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }
            return d[n, m];
        }

        public static int DamerauLevenshteinDistance(string s, string t)
        {
            if (string.IsNullOrEmpty(s)) return t?.Length ?? 0;
            if (string.IsNullOrEmpty(t)) return s.Length;

            int n = s.Length;
            int m = t.Length;
            int[,] d = new int[n + 1, m + 1];

            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = (s[i - 1] == t[j - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);

                    if (i > 1 && j > 1 && s[i - 1] == t[j - 2] && s[i - 2] == t[j - 1])
                    {
                        d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + cost);
                    }
                }
            }
            return d[n, m];
        }
        public int GetDictionaryCount()
        {
            return dictionarySet.Count;
        }
        private bool useDamerau = false;

        public void SetAlgorithm(bool useDamerauAlgorithm)
        {
            useDamerau = useDamerauAlgorithm;
        }
    }
}