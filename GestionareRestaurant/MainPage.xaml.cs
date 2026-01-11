namespace GestionareRestaurant;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Mese verificate o dată";
        else
            CounterBtn.Text = $"Mese verificate de {count} ori";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
}