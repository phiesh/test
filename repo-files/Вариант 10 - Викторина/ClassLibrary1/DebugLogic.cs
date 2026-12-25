using System.Diagnostics;

namespace ClassLibrary1
{
    // Отладочный класс: показывает работу Debug на примере прохождения викторины
    public static class DebugLogic
    {
        public static void Test()
        {
            int[] answers = Logic.NewAnswers(Logic.Questions.Length);
            Logic.TryAnswer(Logic.Questions, answers, 0, Logic.Questions[0].CorrectIndex);
            Logic.TryAnswer(Logic.Questions, answers, 1, Logic.Questions[1].CorrectIndex);

            int correct = Logic.CountCorrect(Logic.Questions, answers);

            Debug.WriteLine("Правильных ответов: " + correct + " из " + Logic.Questions.Length);
            Debug.WriteLineIf(correct < Logic.Questions.Length, "Пройдены не все вопросы");
            Debug.Assert(correct >= 0 && correct <= Logic.Questions.Length,
                "Число правильных ответов должно быть от 0 до 5");
        }
    }
}
