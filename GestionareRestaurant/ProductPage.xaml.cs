using GestionareRestaurant.Models;
using SQLite;
namespace GestionareRestaurant;

public partial class ProductPage : ContentPage
{
    RestaurantTable lp; 

    public ProductPage(RestaurantTable listp)
    {
        InitializeComponent();
        lp = listp;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;
        await App.Database.SaveProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;
        await App.Database.DeleteProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnAddButtonClicked(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            var p = e.SelectedItem as Product;
            var lp2 = new ListProduct()
            {
                RestaurantTableID = lp.ID,
                ProductID = p.ID
            };

            
            await App.Database.SaveListProductAsync(lp2);

            
            await Navigation.PopAsync();
        }
    }
}