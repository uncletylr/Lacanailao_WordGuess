using System;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace WordGuessApplication
{
    public partial class frmGuessWord : Form
    {
        // Settings
        private readonly string[] words = { "karog", "sunflower", "tyler", "razor", "album" };
        private const int MAX_ATTEMPTS = 5;

        // Game State
        private int currentWordIndex = 0;
        private int correctCount = 0;
        private int wrongCount = 0;
        private int currentAttempts = 0;

        public frmGuessWord()
        {
            InitializeComponent();
            // Connect the Enter key to your button1
            this.AcceptButton = button1;
        }

        private void frmGuessWord_Load(object sender, EventArgs e)
        {
            InitializeGameState();
        }

        private void InitializeGameState()
        {
            currentWordIndex = 0;
            correctCount = 0;
            wrongCount = 0;
            currentAttempts = 0;
            ListWrongGuess.Items.Clear();
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            if (currentWordIndex < words.Length)
            {
                DisplayHint();
                lblScore.Text = $"Correct: {correctCount} | Wrong: {wrongCount}";
                lblAttempts.Text = $"Attempts left: {MAX_ATTEMPTS - currentAttempts} / {MAX_ATTEMPTS}";
            }
            else
            {
                FinalizeGame();
            }
        }

        private void DisplayHint()
        {
            string currentWord = words[currentWordIndex];
            StringBuilder hint = new StringBuilder();

            for (int i = 0; i < currentWord.Length; i++)
            {
                // Show first letter, last letter, and spaces. Mask others with '?'
                if (i == 0 || i == currentWord.Length - 1 || currentWord[i] == ' ')
                    hint.Append(currentWord[i]);
                else
                    hint.Append("?");
            }

            lblWord.Text = hint.ToString();
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            string userGuess = txtGuess.Text.Trim().ToLower();
            string targetWord = words[currentWordIndex];

            if (string.IsNullOrWhiteSpace(userGuess))
            {
                MessageBox.Show("Please enter a word before guessing.", "Input Required");
                return;
            }

            if (userGuess == targetWord)
            {
                HandleCorrectGuess(targetWord);
            }
            else
            {
                HandleWrongGuess(userGuess, targetWord);
            }

            txtGuess.Clear();
            txtGuess.Focus();
        }

        private void HandleCorrectGuess(string targetWord)
        {
            correctCount++;
            lblWord.Text = targetWord; // Briefly show the full correct word
            MessageBox.Show($"Correct! The word was: {targetWord}", "Well Done");
            MoveToNextWord();
        }

        private void HandleWrongGuess(string guess, string targetWord)
        {
            currentAttempts++;
            wrongCount++;

            // Adding to ListView (Designer match)
            ListWrongGuess.Items.Add(guess);

            if (currentAttempts >= MAX_ATTEMPTS)
            {
                MessageBox.Show($"Out of attempts! The word was: {targetWord}", "Moving On");
                MoveToNextWord();
            }
            else
            {
                RefreshDisplay();
            }
        }

        private void MoveToNextWord()
        {
            currentWordIndex++;
            currentAttempts = 0;
            ListWrongGuess.Items.Clear();
            RefreshDisplay();
        }

        private void FinalizeGame()
        {
            button1.Enabled = false;
            txtGuess.Enabled = false;

            string status = correctCount == words.Length ? "YOU WON!" : "GAME OVER";
            lblWord.Text = status;

            MessageBox.Show($"{status}\n\nFinal Score:\nCorrect: {correctCount}\nWrong: {wrongCount}", "Game Result");
        }



    }
}

