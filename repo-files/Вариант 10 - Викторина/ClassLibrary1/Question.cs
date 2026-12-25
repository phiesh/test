namespace ClassLibrary1
{
    public class Question
    {
        public string Text { get; set; } = "";
        public string Option1 { get; set; } = "";
        public string Option2 { get; set; } = "";
        public string Option3 { get; set; } = "";
        public int CorrectIndex { get; set; }

        public string GetOption(int index)
        {
            if (index == 0) return Option1;
            if (index == 1) return Option2;
            if (index == 2) return Option3;
            return "";
        }
    }
}
