using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using GestionareRestaurant.Models;

namespace GestionareRestaurant.Data
{
    public class RestaurantDatabase
    {
        readonly SQLiteAsyncConnection _database;

        public RestaurantDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);

           
            _database.CreateTableAsync<RestaurantTable>().Wait();

          
             _database.CreateTableAsync<Product>().Wait(); 
             _database.CreateTableAsync<ListProduct>().Wait(); 
        }

    
        public Task<List<RestaurantTable>> GetTablesAsync()
        {
            return _database.Table<RestaurantTable>().ToListAsync();
        }

        public Task<RestaurantTable> GetTableAsync(int id)
        {
            return _database.Table<RestaurantTable>()
                            .Where(i => i.ID == id)
                            .FirstOrDefaultAsync();
        }

        public Task<int> SaveTableAsync(RestaurantTable table)
        {
            if (table.ID != 0)
            {
                return _database.UpdateAsync(table);
            }
            else
            {
                return _database.InsertAsync(table);
            }
        }

        public Task<int> DeleteTableAsync(RestaurantTable table)
        {
            return _database.DeleteAsync(table);
        }

        

       
        public Task<int> SaveProductAsync(Product product)
        {
             if (product.ID != 0) 
            {
                 return _database.UpdateAsync(product); 
            }
            else
            {
                return _database.InsertAsync(product); 
            }
        }

       
        public Task<int> DeleteProductAsync(Product product)
        {
            return _database.DeleteAsync(product); 
        }

     
        public Task<List<Product>> GetProductsAsync()
        {
             return _database.Table<Product>().ToListAsync(); 
        }

      
        public Task<int> SaveListProductAsync(ListProduct listp)
        {
             if (listp.ID != 0) 
            {
                 return _database.UpdateAsync(listp); 
            }
            else
            {
                return _database.InsertAsync(listp); 
            }
        }

       
        public Task<List<Product>> GetListProductsAsync(int restaurantTableId)
        {
            return _database.QueryAsync<Product>(
                "select P.ID, P.Description from Product P "
                + "inner join ListProduct LP on P.ID = LP.ProductID "
                + "where LP.RestaurantTableID = ?",
               restaurantTableId);
        }
    }
}