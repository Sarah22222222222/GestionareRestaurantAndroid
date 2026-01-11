namespace GestionareRestaurant;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

   
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
       var slist = (Models.RestaurantTable)BindingContext;
         slist.Date = DateTime.UtcNow; 
        await App.Database.SaveTableAsync(slist); 
         await Navigation.PopAsync(); 
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
       var slist = (Models.RestaurantTable)BindingContext; 
        await App.Database.DeleteTableAsync(slist); 
         await Navigation.PopAsync(); 
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((RestaurantTable)this.BindingContext)
        {
            BindingContext = new Product()
        });
    }
}