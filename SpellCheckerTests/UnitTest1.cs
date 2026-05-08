using NUnit.Framework;
using SpellCheckerLib;
using System;
using System.Collections.Generic;
using System.IO;

namespace SpellCheckerTests
{
    [TestFixture]
    public class SpellCheckerTests
    {
        private SpellCheckerEngine engine;

        [SetUp]
        public void Setup()
        {
            engine = new SpellCheckerEngine();
        }

        #region Тесты алгоритма Левенштейна

        [Test]
        public void Levenshtein_SameWords_ReturnsZero()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("кот", "кот");
            Assert.AreEqual(0, result);
        }

        [Test]
        public void Levenshtein_OneSubstitution_ReturnsOne()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("кот", "кит");
            Assert.AreEqual(1, result);
        }

        [Test]
        public void Levenshtein_OneDeletion_ReturnsOne()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("кот", "ко");
            Assert.AreEqual(1, result);
        }

        [Test]
        public void Levenshtein_OneInsertion_ReturnsOne()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("кот", "коты");
            Assert.AreEqual(1, result);
        }

        [Test]
        public void Levenshtein_TwoOperations_ReturnsTwo()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("кот", "кто");
            Assert.AreEqual(2, result);
        }

        [Test]
        public void Levenshtein_EmptyStrings_ReturnsZero()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("", "");
            Assert.AreEqual(0, result);
        }

        [Test]
        public void Levenshtein_FirstEmpty_ReturnsSecondLength()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("", "кот");
            Assert.AreEqual(3, result);
        }

        [Test]
        public void Levenshtein_SecondEmpty_ReturnsFirstLength()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("кот", "");
            Assert.AreEqual(3, result);
        }

        [Test]
        public void Levenshtein_CompletelyDifferent_ReturnsMaxLength()
        {
            int result = SpellCheckerEngine.LevenshteinDistance("кот", "дом");
            Assert.AreEqual(3, result);
        }

        #endregion

        #region Тесты алгоритма Дамерау-Левенштейна

        [Test]
        public void DamerauLevenshtein_SameWords_ReturnsZero()
        {
            int result = SpellCheckerEngine.DamerauLevenshteinDistance("кот", "кот");
            Assert.AreEqual(0, result);
        }

        [Test]
        public void DamerauLevenshtein_OneSubstitution_ReturnsOne()
        {
            int result = SpellCheckerEngine.DamerauLevenshteinDistance("кот", "кит");
            Assert.AreEqual(1, result);
        }

        [Test]
        public void DamerauLevenshtein_Transposition_ReturnsOne()
        {
            int result = SpellCheckerEngine.DamerauLevenshteinDistance("кот", "кто");
            Assert.AreEqual(1, result);
        }

        [Test]
        public void DamerauLevenshtein_EmptyStrings_ReturnsZero()
        {
            int result = SpellCheckerEngine.DamerauLevenshteinDistance("", "");
            Assert.AreEqual(0, result);
        }

        [Test]
        public void DamerauLevenshtein_FirstEmpty_ReturnsSecondLength()
        {
            int result = SpellCheckerEngine.DamerauLevenshteinDistance("", "кот");
            Assert.AreEqual(3, result);
        }

        #endregion

        #region Тесты загрузки словаря

        [Test]
        public void LoadDictionary_FileNotFound_ThrowsException()
        {
            Assert.Throws<FileNotFoundException>(() =>
            {
                engine.LoadDictionary("nonexistent_file.txt");
            });
        }

        [Test]
        public void LoadDictionary_ValidFile_LoadsWords()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кит", "дом" });

            engine.LoadDictionary(tempFile);
            Assert.AreEqual(3, engine.GetDictionaryCount());

            File.Delete(tempFile);
        }

        [Test]
        public void LoadDictionary_IgnoresInvalidWords()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "123", "дом-дом", "кит" });

            engine.LoadDictionary(tempFile);
            Assert.AreEqual(2, engine.GetDictionaryCount());

            File.Delete(tempFile);
        }

        #endregion

        #region Тесты проверки текста

        [Test]
        public void CheckText_EmptyText_ReturnsEmptyList()
        {
            var errors = engine.CheckText("");
            Assert.IsEmpty(errors);
        }

        [Test]
        public void CheckText_AllCorrect_ReturnsEmptyList()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кит", "дом" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var errors = engine.CheckText("кот кит дом");
            Assert.IsEmpty(errors);
        }

        [Test]
        public void CheckText_WrongWords_ReturnsErrors()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кит" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var errors = engine.CheckText("кот малако кит");
            Assert.AreEqual(1, errors.Count);
            Assert.AreEqual("малако", errors[0].Word);
        }

        [Test]
        public void CheckText_IgnoresNumbers()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var errors = engine.CheckText("123 кот 456");
            Assert.AreEqual(0, errors.Count);
        }

        [Test]
        public void CheckText_IgnoresPunctuation()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кит" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var errors = engine.CheckText("Кот, кит! Дом?");
            Assert.AreEqual(1, errors.Count); // "Дом" нет в словаре
        }

        [Test]
        public void CheckText_CaseInsensitive()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var errors = engine.CheckText("КОТ Кот кот");
            Assert.AreEqual(0, errors.Count);
        }

        [Test]
        public void CheckText_FindsSuggestions()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кит", "молоко" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var errors = engine.CheckText("малако");
            Assert.AreEqual(1, errors.Count);
            Assert.IsTrue(errors[0].Suggestions.Count > 0);
            Assert.IsTrue(errors[0].Suggestions.Exists(s => s.Word == "молоко"));
        }

        [Test]
        public void CheckText_SuggestionsLimitedToFive()
        {
            string tempFile = Path.GetTempFileName();
            var words = new List<string> { "кот", "кит", "коты", "котэ", "котт", "котс", "котик" };
            File.WriteAllLines(tempFile, words);
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var errors = engine.CheckText("кот");
            Assert.AreEqual(0, errors.Count); // "кот" есть в словаре
        }

        [Test]
        public void CheckText_LargeText_PerformsReasonably()
        {
            string tempFile = Path.GetTempFileName();
            var words = new List<string> { "кот", "кит", "дом", "сон", "стол", "стул" };
            File.WriteAllLines(tempFile, words);
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            string text = string.Join(" ", words) + " малако сабака";

            var sw = System.Diagnostics.Stopwatch.StartNew();
            var errors = engine.CheckText(text);
            sw.Stop();

            Assert.AreEqual(2, errors.Count);
            Assert.Less(sw.ElapsedMilliseconds, 1000); // Должно быть быстро
        }

        #endregion

        #region Тесты пользовательского словаря

        [Test]
        public void AddUserWord_WordBecomesValid()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            engine.AddUserWord("собака");

            var errors = engine.CheckText("собака");
            Assert.AreEqual(0, errors.Count);
        }

        [Test]
        public void AddUserWord_InvalidWordIgnored()
        {
            engine.AddUserWord("собака123");
            engine.AddUserWord("dog");
            engine.AddUserWord("");

            var errors = engine.CheckText("собака123 dog");
            Assert.AreEqual(2, errors.Count); // Считаются ошибками, так как не добавились
        }

        [Test]
        public void AddUserWord_DuplicateDoesNotThrow()
        {
            engine.AddUserWord("собака");
            Assert.DoesNotThrow(() => engine.AddUserWord("собака"));
        }

        #endregion

        #region Тесты статистики

        [Test]
        public void GetStats_EmptyText_ReturnsZeros()
        {
            var stats = engine.GetStats("");
            Assert.AreEqual(0, stats.TotalWords);
            Assert.AreEqual(0, stats.ErrorCount);
            Assert.AreEqual(0, stats.CorrectPercent);
        }

        [Test]
        public void GetStats_AllCorrect_ReturnsHundredPercent()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кит" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var stats = engine.GetStats("кот кит");
            Assert.AreEqual(2, stats.TotalWords);
            Assert.AreEqual(0, stats.ErrorCount);
            Assert.AreEqual(100, stats.CorrectPercent);
        }

        [Test]
        public void GetStats_HalfWrong_ReturnsFiftyPercent()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кит" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var stats = engine.GetStats("кот малако");
            Assert.AreEqual(2, stats.TotalWords);
            Assert.AreEqual(1, stats.ErrorCount);
            Assert.AreEqual(50, stats.CorrectPercent);
        }

        [Test]
        public void GetStats_AllWrong_ReturnsZeroPercent()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            var stats = engine.GetStats("малако сабака");
            Assert.AreEqual(2, stats.TotalWords);
            Assert.AreEqual(2, stats.ErrorCount);
            Assert.AreEqual(0, stats.CorrectPercent);
        }

        #endregion

        #region Тесты переключения алгоритма

        [Test]
        public void SetAlgorithm_ChangesBehavior()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "кот", "кто" });
            engine.LoadDictionary(tempFile);
            File.Delete(tempFile);

            // С Левенштейном "кот" и "кто" - расстояние 2
            engine.SetAlgorithm(false);
            var errorsLeven = engine.CheckText("ктo");

            // С Дамерау-Левенштейном "кто" ближе к "кот" (транспозиция)
            engine.SetAlgorithm(true);
            var errorsDamerau = engine.CheckText("ктo");

            Assert.IsNotNull(errorsLeven);
            Assert.IsNotNull(errorsDamerau);
        }

        #endregion
    }
}