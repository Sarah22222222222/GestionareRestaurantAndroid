using SQLite;
using SQLiteNetExtensions.Attributes;


namespace GestionareRestaurant.Models
{
    public class ListProduct
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        
        [SQLiteNetExtensions.Attributes.ForeignKey(typeof(RestaurantTable))]
        public int RestaurantTableID { get; set; }

        [SQLiteNetExtensions.Attributes.ForeignKey(typeof(Product))]
        public int ProductID { get; set; }
    }
}