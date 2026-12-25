using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        bool desktop;
        int index;
        int[] answers = Logic.NewAnswers(Logic.Questions.Length);

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            desktop = DeviceInfo.Platform == DevicePlatform.WinUI;

            if (desktop == true)
            {
                ReviewBlock.IsVisible = false;
                StartGame();
            }
            else
            {
                QuizBlock.IsVisible = false;
                ResultBlock.IsVisible = false;
                ShowReview();
            }
        }

        void StartGame()
        {
            index = 0;
            answers = Logic.NewAnswers(Logic.Questions.Length);
            ResultBlock.IsVisible = false;
            QuizBlock.IsVisible = true;
            ShowQuestion();
        }

        void ShowQuestion()
        {
            Question question = Logic.Questions[index];
            ProgressLabel.Text = "Вопрос " + (index + 1) + " из " + Logic.Questions.Length;
            QuestionLabel.Text = question.Text;
            Option1.Content = question.Option1;
            Option2.Content = question.Option2;
            Option3.Content = question.Option3;

            Option1.IsChecked = false;
            Option2.IsChecked = false;
            Option3.IsChecked = false;
            Option1.IsEnabled = true;
            Option2.IsEnabled = true;
            Option3.IsEnabled = true;

            FeedbackLabel.Text = "";
            FeedbackLabel.TextColor = Colors.Black;
            NextButton.Text = "Ответить";
        }

        void OnNextClicked(object sender, EventArgs e)
        {
            if (answers[index] == -1)
            {
                int option = SelectedOption();

                if (Logic.TryAnswer(Logic.Questions, answers, index, option) == false)
                {
                    FeedbackLabel.Text = "Выберите один из вариантов ответа";
                    FeedbackLabel.TextColor = Colors.Red;
                    return;
                }

                Option1.IsEnabled = false;
                Option2.IsEnabled = false;
                Option3.IsEnabled = false;
                ShowFeedback();
                NextButton.Text = Logic.IsLast(index, Logic.Questions.Length) == true ? "Результат" : "Далее";
                return;
            }

            if (Logic.IsLast(index, Logic.Questions.Length) == true)
            {
                ShowResult();
                return;
            }

            Logic.MoveNext(answers, ref index);
            ShowQuestion();
        }

        int SelectedOption()
        {
            if (Option1.IsChecked) return 0;
            if (Option2.IsChecked) return 1;
            if (Option3.IsChecked) return 2;
            return -1;
        }

        void ShowFeedback()
        {
            Question question = Logic.Questions[index];
            int option = answers[index];

            if (Logic.IsRight(question, option) == true)
            {
                FeedbackLabel.Text = "Верно!";
                FeedbackLabel.TextColor = Colors.Green;
            }
            else
            {
                FeedbackLabel.Text = "Неверно. Правильный ответ: " + question.GetOption(question.CorrectIndex);
                FeedbackLabel.TextColor = Colors.Red;
            }
        }

        void ShowResult()
        {
            QuizBlock.IsVisible = false;
            ResultBlock.IsVisible = true;
            ResultLabel.Text = "Правильных ответов: " + Logic.CountCorrect(Logic.Questions, answers) +
                " из " + Logic.Questions.Length;
            ResultList.ItemsSource = Logic.BuildResultLines(Logic.Questions, answers);
        }

        void OnNewGameClicked(object sender, EventArgs e)
        {
            StartGame();
        }

        void ShowReview()
        {
            ReviewBlock.IsVisible = true;
            ReviewList.ItemsSource = Logic.BuildReviewLines(Logic.Questions);
        }
    }
}
