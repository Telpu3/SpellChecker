using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SpellCheckerLib;

namespace SpellCheckerUI
{
    public partial class Form1 : Form
    {
        private SpellCheckerEngine engine = new SpellCheckerEngine();
        public Form1()
        {
            InitializeComponent();
            lstErrors.Items.Clear();
            LoadDictionary();
        }
        private void LoadDictionary()
        {
            try
            {
                string dictPath = Path.Combine(Application.StartupPath, "Dictionaries", "russian.txt");
                engine.LoadDictionary(dictPath);
                lblStats.Text = $"Словарь загружен. Слов: {engine.GetDictionaryCount()}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки словаря: {ex.Message}");
            }
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            string text = rtbInput.Text;

            var sw = System.Diagnostics.Stopwatch.StartNew();
            var errors = engine.CheckText(text);
            sw.Stop();

            var stats = engine.GetStats(text);
            lblStats.Text = $"Слов: {stats.TotalWords} | Ошибок: {stats.ErrorCount} | Правильно: {stats.CorrectPercent}% | Время: {sw.ElapsedMilliseconds} мс";

            // Показываем результат в rtbOutput с подсветкой
            rtbOutput.Text = rtbInput.Text;
            HighlightErrors(errors);

            // Заполняем список ошибок
            lstErrors.Items.Clear();
            foreach (var err in errors)
            {
                string suggestions = err.Suggestions.Count > 0
                    ? string.Join(", ", err.Suggestions.Take(3).Select(s => s.Word))
                    : "нет вариантов";
                lstErrors.Items.Add($"{err.Word} → {suggestions}");
            }

        }
        private void HighlightErrors(List<SpellError> errors)
        {
            foreach (var err in errors)
            {
                rtbOutput.Select(err.Index, err.Length);
                rtbOutput.SelectionBackColor = Color.LightPink;
            }
            rtbOutput.Select(0, 0);
        }

        private void btnAddWord_Click(object sender, EventArgs e)
        {
            string selectedWord = rtbInput.SelectedText.Trim().ToLower();

            if (string.IsNullOrEmpty(selectedWord))
            {
                MessageBox.Show("Выделите слово для добавления в словарь.");
                return;
            }

            // Оставляем только буквы
            selectedWord = System.Text.RegularExpressions.Regex.Replace(selectedWord, @"[^а-яё]", "");

            if (string.IsNullOrEmpty(selectedWord))
            {
                MessageBox.Show("Слово должно содержать только русские буквы.");
                return;
            }

            engine.AddUserWord(selectedWord);
            MessageBox.Show($"Слово '{selectedWord}' добавлено в пользовательский словарь.");

            // Обновляем проверку
            btnCheck_Click(sender, e);
        }
        private void chkDamerau_CheckedChanged(object sender, EventArgs e)
        {
            engine.SetAlgorithm(chkDamerau.Checked);
            btnCheck_Click(sender, e); // перепроверяем текст
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
