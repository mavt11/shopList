using Microsoft.Data.Sqlite;
using ShopList.Maui.Models;

namespace ShopList.Maui.Data
{
    public static class AppSqliteDatabase
    {
        private const string DatabaseName = "ShopList.db3";
        private static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseName);

        // proposito: crear una base de datos, sino existe
        public static async Task InitializeDatabaseAsync()
        {
            using var connection = new SqliteConnection($"Data source={DatabasePath}");
            //Abrimos conexion
            await connection.OpenAsync();
            // creamos la tabla de la base de datos
            using var query = connection.CreateCommand();
            query.CommandText =
                 @"CREATE TABLE IF NOT EXISTS ShopListItems(
             Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
             Nombre NVARCHAR(64) NOT NULL,
             Cantidad INTEGER NOT NULL DEFAULT(1),
             Comprado INTERGER NOT NULL DEFAULT(0)
         );";
            await query.ExecuteNonQueryAsync();

        }
        public static async Task<IEnumerable<ShopListItem>> GetAllsync()
        {
            using var connection = new SqliteConnection($"Data source={DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText =
                 @"SELECT * FROM ShopListItems;";
            var reader = await query.ExecuteReaderAsync();
            var items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };
                items.Add(item);
            }
            return items;
        }

        public static async Task AddAsync(ShopListItem item) 
        {
            using var connection = new SqliteConnection($"Data source={DatabasePath}");
            //Abrimos conexion
            await connection.OpenAsync();
            // creamos la tabla de la base de datos
            using var query = connection.CreateCommand();
            query.CommandText = @"INSERT INTO ShopListItems
            (Nombre, Cantidad, Comprado)
            VALUES($Nombre,$Cantidad, $Comprado);";
            query.Parameters.AddWithValue("$Nombre", item.Nombre);
            query.Parameters.AddWithValue("$Cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$Comprado", item.Comprado);
            await query.ExecuteNonQueryAsync();
        }

        public static async Task DeleteAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data source={DatabasePath}");
            //Abrimos conexion
            await connection.OpenAsync();
            // creamos la tabla de la base de datos
            using var query = connection.CreateCommand();
            query.CommandText = @"DELETE FROM ShopListItems WHERE Id=$id;";
            query.Parameters.AddWithValue("$id", item.Id);
            await query.ExecuteNonQueryAsync();
        }
    }
}
 