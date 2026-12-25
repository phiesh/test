using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly ExpenseBook _book = new ExpenseBook();

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            CategoryPicker.ItemsSource = ExpenseBook.Categories;
            DatePicker.Date = DateTime.Today;
            DatePicker.MaximumDate = DateTime.Today;
        }

        private void Refresh()
        {
            ExpensesView.ItemsSource = null;
            ExpensesView.ItemsSource = _book.Items.ToList();
        }

        private async void OnAddClicked(object? sender, EventArgs e)
        {
            string category = CategoryPicker.SelectedItem?.ToString() ?? string.Empty;

            if (!_book.TryAdd(AmountEntry.Text, category, DatePicker.Date, DescriptionEntry.Text, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            AmountEntry.Text = string.Empty;
            DescriptionEntry.Text = string.Empty;
            Refresh();
            DebugLogic.Write("Добавлен расход: " + category);
        }

        private void OnDeleteClicked(object? sender, EventArgs e)
        {
            Expense? item = ExpensesView.SelectedItem as Expense;

            if (_book.Remove(item))
            {
                Refresh();
                DebugLogic.Write("Расход удалён");
            }
        }
    }
}
