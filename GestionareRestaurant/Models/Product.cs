using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Collections.Generic;


namespace GestionareRestaurant.Models
{
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string Description { get; set; }

        [OneToMany] // Un preparat poate apărea în mai multe liste/mese
        public List<ListProduct> ListProducts { get; set; }
    }
}