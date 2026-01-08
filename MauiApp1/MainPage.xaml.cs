namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

            // The Clicked handler is wired in XAML via Clicked="OnCounterClicked" when using the visual editor
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (CounterBtn == null)
                return;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
