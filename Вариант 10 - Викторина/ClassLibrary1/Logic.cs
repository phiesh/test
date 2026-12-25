namespace ClassLibrary1
{
    public static class Logic
    {
        // Пять вопросов викторины
        public static readonly Question[] Questions = new Question[]
        {
            new Question { Text = "Сколько будет 2 + 2?", Option1 = "3", Option2 = "4", Option3 = "5", CorrectIndex = 1 },
            new Question { Text = "Какая планета ближе к Солнцу?", Option1 = "Венера", Option2 = "Земля", Option3 = "Меркурий", CorrectIndex = 2 },
            new Question { Text = "Какой язык используется в .NET?", Option1 = "C#", Option2 = "HTML", Option3 = "SQL", CorrectIndex = 0 },
            new Question { Text = "Сколько сторон у треугольника?", Option1 = "2", Option2 = "3", Option3 = "4", CorrectIndex = 1 },
            new Question { Text = "В каком городе Эйфелева башня?", Option1 = "Лондон", Option2 = "Рим", Option3 = "Париж", CorrectIndex = 2 }
        };

        // Новый массив ответов: -1 — ответа ещё нет
        public static int[] NewAnswers(int count)
        {
            int[] answers = new int[count];
            for (int i = 0; i < count; i++) answers[i] = -1;
            return answers;
        }

        // Подтвердить ответ: вопрос в границах, вариант 0..2, ответ ещё не дан
        public static bool TryAnswer(Question[] questions, int[] answers, int index, int option)
        {
            if (index < 0 || index >= questions.Length) return false;
            if (option < 0 || option > 2) return false;
            if (answers[index] != -1) return false;
            answers[index] = option;
            return true;
        }

        public static bool IsRight(Question question, int option)
        {
            return option == question.CorrectIndex;
        }

        public static bool IsLast(int index, int total)
        {
            return index == total - 1;
        }

        // Переход дальше: только после ответа и не за последним вопросом
        public static bool MoveNext(int[] answers, ref int index)
        {
            if (index >= answers.Length - 1) return false;
            if (answers[index] == -1) return false;
            index = index + 1;
            return true;
        }

        public static int CountCorrect(Question[] questions, int[] answers)
        {
            int count = 0;
            for (int i = 0; i < questions.Length; i++)
            {
                if (answers[i] == questions[i].CorrectIndex) count++;
            }
            return count;
        }

        // Итог для ПК: вопрос, выбранный ответ, правильный ответ
        public static List<string> BuildResultLines(Question[] questions, int[] answers)
        {
            List<string> lines = new List<string>();
            for (int i = 0; i < questions.Length; i++)
            {
                Question q = questions[i];
                lines.Add((i + 1) + ". " + q.Text + "\n" +
                    "Ваш ответ: " + q.GetOption(answers[i]) + "\n" +
                    "Правильный ответ: " + q.GetOption(q.CorrectIndex));
            }
            return lines;
        }

        // Список для телефона: правильный вариант с галочкой
        public static List<string> BuildReviewLines(Question[] questions)
        {
            List<string> lines = new List<string>();
            for (int i = 0; i < questions.Length; i++)
            {
                Question q = questions[i];
                string a = (q.CorrectIndex == 0 ? "✓ " : "   ") + q.Option1;
                string b = (q.CorrectIndex == 1 ? "✓ " : "   ") + q.Option2;
                string c = (q.CorrectIndex == 2 ? "✓ " : "   ") + q.Option3;
                lines.Add((i + 1) + ". " + q.Text + "\n" + a + "\n" + b + "\n" + c);
            }
            return lines;
        }
    }
}
