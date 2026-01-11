using GestionareRestaurant.Models;

namespace GestionareRestaurant;

public partial class ListEntryPage : ContentPage
{
    public ListEntryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Încarc? mesele din baza de date la deschiderea paginii
         listView.ItemsSource = await App.Database.GetTablesAsync(); 
	}

    async void OnTableAddedClicked(object sender, EventArgs e)
    {
        // Navigheaz? c?tre pagina de detalii pentru o mas? nou?
        await Navigation.PushAsync(new ListPage
        {
            BindingContext = new RestaurantTable()
        });
    }

    async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            // Navigheaz? c?tre pagina de detalii pentru masa selectat?
            await Navigation.PushAsync(new ListPage
            {
                BindingContext = e.SelectedItem as RestaurantTable
            });
        }
    }
}