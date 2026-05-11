using System.Collections.Generic;

namespace SpellCheckerLib
{
    public class SpellError
    {
        public string Word { get; set; }
        public int Index { get; set; }
        public int Length { get; set; }
        public List<Suggestion> Suggestions { get; set; }
    }

    public class Suggestion
    {
        public string Word { get; set; }
        public int Distance { get; set; }
    }

    public class Stats
    {
        public int TotalWords { get; set; }//Количество слов
        public int ErrorCount { get; set; }//Количество ошибок
        public int CorrectPercent { get; set; }//Процент успеха
    }
}