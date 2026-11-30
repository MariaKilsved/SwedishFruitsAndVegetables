namespace SwedishFruitsAndVegetables
{
    public partial class MainPage : ContentPage
    {
        private const string BestScoreKey = "BestQuizScore";

        private readonly FruitQuiz _quiz = new();
        private int _bestScore;

        public MainPage()
        {
            InitializeComponent();
            _bestScore = Preferences.Default.Get(BestScoreKey, 0);
            UpdateBestScoreHeader();
        }

        private void OnStartClicked(object? sender, EventArgs e)
        {
            _quiz.StartRound();
            WelcomeView.IsVisible = false;
            ResultView.IsVisible = false;
            QuizView.IsVisible = true;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            var question = _quiz.CurrentQuestion;
            QuestionNumberLabel.Text = $"Fråga {_quiz.QuestionNumber} av {FruitQuiz.QuestionsPerRound}";
            ScoreLabel.Text = $"Poäng {_quiz.Score}";
            QuizProgress.Progress = (double)_quiz.QuestionNumber / FruitQuiz.QuestionsPerRound;
            FruitImage.Source = question.Image;
            SemanticProperties.SetDescription(FruitImage, $"Bild på {question.Name}");

            var buttons = GetOptionButtons();
            for (var index = 0; index < buttons.Length; index++)
            {
                buttons[index].Text = _quiz.Options[index];
                buttons[index].IsEnabled = true;
                buttons[index].BackgroundColor = Colors.White;
                buttons[index].TextColor = Color.FromArgb("#244B36");
                buttons[index].BorderColor = Color.FromArgb("#E0E5DC");
            }

            FeedbackLabel.IsVisible = false;
            NextButton.IsVisible = false;
        }

        private void OnAnswerSelected(object? sender, EventArgs e)
        {
            if (sender is not Button selectedButton)
                return;

            var correctName = _quiz.CorrectAnswer;
            var isCorrect = _quiz.SubmitAnswer(selectedButton.Text);

            foreach (var button in GetOptionButtons())
            {
                button.IsEnabled = false;
                if (button.Text == correctName)
                {
                    button.BackgroundColor = Color.FromArgb("#E0F0DF");
                    button.BorderColor = Color.FromArgb("#6D9A64");
                }
                else if (button == selectedButton)
                {
                    button.BackgroundColor = Color.FromArgb("#FBE6E2");
                    button.BorderColor = Color.FromArgb("#D98578");
                }
            }

            ScoreLabel.Text = $"Poäng {_quiz.Score}";
            FeedbackLabel.Text = isCorrect ? "Rätt svar!" : $"Rätt svar är {correctName}.";
            FeedbackLabel.TextColor = Color.FromArgb(isCorrect ? "#315F42" : "#A34B40");
            FeedbackLabel.IsVisible = true;
            NextButton.Text = _quiz.QuestionNumber == FruitQuiz.QuestionsPerRound - 1 ? "Visa resultat" : "Nästa fråga";
            NextButton.IsVisible = true;
            SemanticScreenReader.Announce(FeedbackLabel.Text);
        }

        private void OnNextClicked(object? sender, EventArgs e)
        {
            if (_quiz.MoveNext())
            {
                ShowQuestion();
                return;
            }

            ShowResult();
        }

        private void ShowResult()
        {
            QuizView.IsVisible = false;
            ResultView.IsVisible = true;
            FinalScoreLabel.Text = $"{_quiz.Score} av {FruitQuiz.QuestionsPerRound}";
            ResultMessageLabel.Text = _quiz.GetResultMessage();

            if (_quiz.Score > _bestScore)
            {
                _bestScore = _quiz.Score;
                Preferences.Default.Set(BestScoreKey, _bestScore);
            }

            BestScoreResultLabel.Text = $"Ditt rekord: {_bestScore} av {FruitQuiz.QuestionsPerRound}";
            UpdateBestScoreHeader();
            SemanticScreenReader.Announce($"Du fick {_quiz.Score} av {FruitQuiz.QuestionsPerRound} poäng.");
        }

        private Button[] GetOptionButtons() => [OptionOne, OptionTwo, OptionThree, OptionFour];

        private void UpdateBestScoreHeader()
        {
            BestScoreHeader.Text = $"Rekord {_bestScore}/{FruitQuiz.QuestionsPerRound}";
        }
    }
}
