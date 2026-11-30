namespace SwedishFruitsAndVegetables;

public sealed record FruitQuestion(string Name, string Image);

public sealed class FruitQuiz
{
    public const int QuestionsPerRound = 6;

    private static readonly FruitQuestion[] FruitList =
    [
        new("Rambutan", "rambutan.jpg"),
        new("Jackfrukt", "jackfrukt.jpg"),
        new("Durian", "durian.png"),
        new("Mangostan", "mangostan.png"),
        new("Drakfrukt", "drakfrukt.png"),
        new("Romanesco", "romanesco.jpg")
    ];

    private readonly Random _random;
    private FruitQuestion[] _roundQuestions = [];
    private string[] _options = [];
    private int _questionIndex;
    private bool _hasStarted;
    private bool _hasAnswered;

    public FruitQuiz(Random? random = null)
    {
        _random = random ?? Random.Shared;
    }

    public int Score { get; private set; }
    public int QuestionNumber => _questionIndex + 1;
    public bool IsComplete { get; private set; }
    public bool HasAnswered => _hasAnswered;
    public FruitQuestion CurrentQuestion => GetCurrentQuestion();
    public string CorrectAnswer => GetCurrentQuestion().Name;
    public IReadOnlyList<string> Options => _options;

    public void StartRound()
    {
        _roundQuestions = Shuffle(FruitList).ToArray();
        _questionIndex = 0;
        Score = 0;
        IsComplete = false;
        _hasStarted = true;
        PrepareQuestion();
    }

    public bool SubmitAnswer(string answer)
    {
        EnsureQuestionActive();
        if (_hasAnswered)
            throw new InvalidOperationException("An answer has already been submitted for this question.");
        if (!_options.Contains(answer, StringComparer.Ordinal))
            throw new ArgumentException("The answer must be one of the displayed options.", nameof(answer));

        _hasAnswered = true;
        var isCorrect = answer == CorrectAnswer;
        if (isCorrect)
            Score++;

        return isCorrect;
    }

    public bool MoveNext()
    {
        EnsureQuestionActive();
        if (!_hasAnswered)
            throw new InvalidOperationException("Submit an answer before moving to the next question.");

        if (_questionIndex == QuestionsPerRound - 1)
        {
            IsComplete = true;
            return false;
        }

        _questionIndex++;
        PrepareQuestion();
        return true;
    }

    public string GetResultMessage()
    {
        if (!IsComplete)
            throw new InvalidOperationException("The round must be complete before retrieving its result.");

        return Score == QuestionsPerRound
            ? "Full pott! Du kan dina frukter."
            : Score >= 4 ? "Snyggt spelat!" : "Bra försök. Spela en gång till!";
    }

    private FruitQuestion GetCurrentQuestion()
    {
        EnsureQuestionActive();
        return _roundQuestions[_questionIndex];
    }

    private void PrepareQuestion()
    {
        _hasAnswered = false;
        var question = _roundQuestions[_questionIndex];
        var distractors = Shuffle(FruitList.Where(fruit => fruit.Name != question.Name))
            .Take(3)
            .Append(question);
        _options = Shuffle(distractors)
            .Select(fruit => fruit.Name)
            .ToArray();
    }

    private IEnumerable<T> Shuffle<T>(IEnumerable<T> items) => items.OrderBy(_ => _random.Next());

    private void EnsureQuestionActive()
    {
        if (!_hasStarted || IsComplete)
            throw new InvalidOperationException("There is no active question.");
    }
}
