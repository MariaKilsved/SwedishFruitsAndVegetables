namespace SwedishFruitsAndVegetables
{
    public partial class MainPage : ContentPage
    {
        private const int QuestionsPerRound = 6;
        private const string BestScoreKey = "BestQuizScore";

        private readonly (string Name, string Image)[] _fruitList =
        [
            ("Rambutan", "rambutan.jpg"),
            ("Jackfrukt", "jackfrukt.jpg"),
            ("Durian", "durian.png"),
            ("Mangostan", "mangostan.png"),
            ("Drakfrukt", "drakfrukt.png"),
            ("Romanesco", "romanesco.jpg")
        ];

        private List<(string Name, string Image)> _roundQuestions = [];
        private int _questionIndex;
        private int _score;
        private int _bestScore;

        public MainPage()
        {
            InitializeComponent();
            _bestScore = Preferences.Default.Get(BestScoreKey, 0);
            UpdateBestScoreHeader();
        }

        private void OnStartClicked(object? sender, EventArgs e)
        {
            _roundQuestions = _fruitList.OrderBy(_ => Random.Shared.Next()).ToList();
            _questionIndex = 0;
            _score = 0;
            WelcomeView.IsVisible = false;
            ResultView.IsVisible = false;
            QuizView.IsVisible = true;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            var question = _roundQuestions[_questionIndex];
            QuestionNumberLabel.Text = $"Fråga {_questionIndex + 1} av {QuestionsPerRound}";
            ScoreLabel.Text = $"Poäng {_score}";
            QuizProgress.Progress = (double)(_questionIndex + 1) / QuestionsPerRound;
            FruitImage.Source = question.Image;
            SemanticProperties.SetDescription(FruitImage, $"Bild på {question.Name}");

            var options = _fruitList
                .Where(fruit => fruit.Name != question.Name)
                .OrderBy(_ => Random.Shared.Next())
                .Take(3)
                .Select(fruit => fruit.Name)
                .Append(question.Name)
                .OrderBy(_ => Random.Shared.Next())
                .ToArray();

            var buttons = GetOptionButtons();
            for (var index = 0; index < buttons.Length; index++)
            {
                buttons[index].Text = options[index];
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

            var correctName = _roundQuestions[_questionIndex].Name;
            var isCorrect = selectedButton.Text == correctName;
            if (isCorrect)
                _score++;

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

            ScoreLabel.Text = $"Poäng {_score}";
            FeedbackLabel.Text = isCorrect ? "Rätt svar!" : $"Rätt svar är {correctName}.";
            FeedbackLabel.TextColor = Color.FromArgb(isCorrect ? "#315F42" : "#A34B40");
            FeedbackLabel.IsVisible = true;
            NextButton.Text = _questionIndex == QuestionsPerRound - 1 ? "Visa resultat" : "Nästa fråga";
            NextButton.IsVisible = true;
            SemanticScreenReader.Announce(FeedbackLabel.Text);
        }

        private void OnNextClicked(object? sender, EventArgs e)
        {
            _questionIndex++;
            if (_questionIndex < QuestionsPerRound)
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
            FinalScoreLabel.Text = $"{_score} av {QuestionsPerRound}";
            ResultMessageLabel.Text = _score == QuestionsPerRound
                ? "Full pott! Du kan dina frukter."
                : _score >= 4 ? "Snyggt spelat!" : "Bra försök. Spela en gång till!";

            if (_score > _bestScore)
            {
                _bestScore = _score;
                Preferences.Default.Set(BestScoreKey, _bestScore);
            }

            BestScoreResultLabel.Text = $"Ditt rekord: {_bestScore} av {QuestionsPerRound}";
            UpdateBestScoreHeader();
            SemanticScreenReader.Announce($"Du fick {_score} av {QuestionsPerRound} poäng.");
        }

        private Button[] GetOptionButtons() => [OptionOne, OptionTwo, OptionThree, OptionFour];

        private void UpdateBestScoreHeader()
        {
            BestScoreHeader.Text = $"Rekord {_bestScore}/{QuestionsPerRound}";
        }
    }
}
