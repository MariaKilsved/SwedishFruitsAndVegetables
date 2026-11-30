using SwedishFruitsAndVegetables;

namespace UnitTests;

public class FruitQuizTests
{
    [Fact]
    public void StartRoundCreatesSixDistinctQuestionsWithFourUniqueOptionsEach()
    {
        var quiz = new FruitQuiz(new Random(1234));
        quiz.StartRound();
        var questionNames = new HashSet<string>(StringComparer.Ordinal);

        for (var index = 0; index < FruitQuiz.QuestionsPerRound; index++)
        {
            Assert.True(questionNames.Add(quiz.CurrentQuestion.Name));
            Assert.Equal(4, quiz.Options.Count);
            Assert.Equal(4, quiz.Options.Distinct(StringComparer.Ordinal).Count());
            Assert.Contains(quiz.CorrectAnswer, quiz.Options);
            Assert.Equal(index + 1, quiz.QuestionNumber);

            quiz.SubmitAnswer(quiz.CorrectAnswer);
            Assert.Equal(index < FruitQuiz.QuestionsPerRound - 1, quiz.MoveNext());
        }

        Assert.Equal(FruitQuiz.QuestionsPerRound, questionNames.Count);
        Assert.True(quiz.IsComplete);
    }

    [Fact]
    public void SubmitAnswerScoresCorrectAnswersAndDoesNotScoreIncorrectAnswers()
    {
        var quiz = new FruitQuiz(new Random(1234));
        quiz.StartRound();

        Assert.True(quiz.SubmitAnswer(quiz.CorrectAnswer));
        Assert.Equal(1, quiz.Score);
        Assert.True(quiz.MoveNext());

        var incorrectAnswer = quiz.Options.First(option => option != quiz.CorrectAnswer);
        Assert.False(quiz.SubmitAnswer(incorrectAnswer));
        Assert.Equal(1, quiz.Score);
    }

    [Fact]
    public void SubmitAnswerRejectsValuesThatWereNotDisplayed()
    {
        var quiz = new FruitQuiz(new Random(1234));
        quiz.StartRound();

        Assert.Throws<ArgumentException>(() => quiz.SubmitAnswer("Not an option"));
        Assert.False(quiz.HasAnswered);
        Assert.Equal(0, quiz.Score);
    }

    [Fact]
    public void SubmitAnswerCanOnlyBeCalledOncePerQuestion()
    {
        var quiz = new FruitQuiz(new Random(1234));
        quiz.StartRound();
        quiz.SubmitAnswer(quiz.CorrectAnswer);

        Assert.Throws<InvalidOperationException>(() => quiz.SubmitAnswer(quiz.CorrectAnswer));
        Assert.Equal(1, quiz.Score);
    }

    [Fact]
    public void MoveNextRequiresAnAnswer()
    {
        var quiz = new FruitQuiz(new Random(1234));
        quiz.StartRound();

        Assert.Throws<InvalidOperationException>(() => quiz.MoveNext());
        Assert.Equal(1, quiz.QuestionNumber);
    }

    [Theory]
    [InlineData(6, "Full pott! Du kan dina frukter.")]
    [InlineData(4, "Snyggt spelat!")]
    [InlineData(3, "Bra försök. Spela en gång till!")]
    public void GetResultMessageReflectsTheFinalScore(int correctAnswers, string expectedMessage)
    {
        var quiz = new FruitQuiz(new Random(1234));
        CompleteRound(quiz, correctAnswers);

        Assert.Equal(expectedMessage, quiz.GetResultMessage());
    }

    private static void CompleteRound(FruitQuiz quiz, int correctAnswers)
    {
        quiz.StartRound();

        for (var index = 0; index < FruitQuiz.QuestionsPerRound; index++)
        {
            var answer = index < correctAnswers
                ? quiz.CorrectAnswer
                : quiz.Options.First(option => option != quiz.CorrectAnswer);
            quiz.SubmitAnswer(answer);
            Assert.Equal(index < FruitQuiz.QuestionsPerRound - 1, quiz.MoveNext());
        }
    }
}
