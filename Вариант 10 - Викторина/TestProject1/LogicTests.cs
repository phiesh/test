using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Questions_HasFive()
        {
            Assert.Equal(5, Logic.Questions.Length);
        }

        [Fact]
        public void NewAnswers_AllMinusOne()
        {
            int[] answers = Logic.NewAnswers(5);
            Assert.Equal(5, answers.Length);
            for (int i = 0; i < answers.Length; i++)
            {
                Assert.Equal(-1, answers[i]);
            }
        }

        [Fact]
        public void TryAnswer_Valid_SavesOption()
        {
            int[] answers = Logic.NewAnswers(5);
            Assert.True(Logic.TryAnswer(Logic.Questions, answers, 0, 1));
            Assert.Equal(1, answers[0]);
        }

        [Fact]
        public void TryAnswer_InvalidOption_ReturnsFalse()
        {
            int[] answers = Logic.NewAnswers(5);
            Assert.False(Logic.TryAnswer(Logic.Questions, answers, 0, -1));
            Assert.False(Logic.TryAnswer(Logic.Questions, answers, 0, 3));
            Assert.Equal(-1, answers[0]);
        }

        [Fact]
        public void TryAnswer_SecondTime_ReturnsFalse()
        {
            int[] answers = Logic.NewAnswers(5);
            Logic.TryAnswer(Logic.Questions, answers, 0, 1);
            Assert.False(Logic.TryAnswer(Logic.Questions, answers, 0, 2));
            Assert.Equal(1, answers[0]);
        }

        [Fact]
        public void IsRight_ChecksCorrectIndex()
        {
            Assert.True(Logic.IsRight(Logic.Questions[0], 1));
            Assert.False(Logic.IsRight(Logic.Questions[0], 0));
        }

        [Fact]
        public void MoveNext_BeforeAnswer_ReturnsFalse()
        {
            int[] answers = Logic.NewAnswers(5);
            int index = 0;
            Assert.False(Logic.MoveNext(answers, ref index));
            Assert.Equal(0, index);
        }

        [Fact]
        public void MoveNext_AfterAnswer_GoesForward()
        {
            int[] answers = Logic.NewAnswers(5);
            Logic.TryAnswer(Logic.Questions, answers, 0, 1);
            int index = 0;
            Assert.True(Logic.MoveNext(answers, ref index));
            Assert.Equal(1, index);
        }

        [Fact]
        public void MoveNext_OnLastQuestion_StaysInRange()
        {
            int[] answers = Logic.NewAnswers(5);
            Logic.TryAnswer(Logic.Questions, answers, 4, 2);
            int index = 4;
            Assert.False(Logic.MoveNext(answers, ref index));
            Assert.Equal(4, index);
        }

        [Fact]
        public void CountCorrect_CountsRightAnswers()
        {
            int[] answers = Logic.NewAnswers(5);
            Logic.TryAnswer(Logic.Questions, answers, 0, 1);
            Logic.TryAnswer(Logic.Questions, answers, 1, 0);
            Logic.TryAnswer(Logic.Questions, answers, 2, 0);

            Assert.Equal(2, Logic.CountCorrect(Logic.Questions, answers));
        }
    }
}
