using System;
using System.IO;
using GestionareRestaurant.Data; 

namespace GestionareRestaurant
{
    public partial class App : Application
    {
       
        static RestaurantDatabase database;

        public static RestaurantDatabase Database
        {
            get
            {
                if (database == null)
                {
                   
                    database = new RestaurantDatabase(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Restaurant.db3"));
                }
                return database;
            }
        }

        public App()
        {
             InitializeComponent(); 
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
           
            return new Window(new AppShell());
        }
    }
}