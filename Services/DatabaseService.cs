using AppCRUD.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppCRUD.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _connection;

        // 1. Definir la ruta donde se guardará el archivo en el dispositivo
        private string GetDatabasePath()
        {
            string dbName = "MiBaseDatos.db3";
            // LocalApplicationData asegura que se guarde en el almacenamiento privado de la app
            return Path.Combine(FileSystem.AppDataDirectory, dbName);
        }

        // 2. Inicializar la conexión de forma asíncrona
        private async Task InitAsync()
        {
            if (_connection != null)
                return;

            // Creamos la conexión con la ruta del dispositivo
            _connection = new SQLiteAsyncConnection(GetDatabasePath());

            // Crea la tabla automáticamente si no existe en el archivo
            await _connection.CreateTableAsync<Producto>();
        }

        // ==========================================
        // MÉTODOS DEL CRUD
        // ==========================================

        // Leer todos los productos (Read)
        public async Task<List<Producto>> GetProductosAsync()
        {
            await InitAsync();
            return await _connection.Table<Producto>().ToListAsync();
        }

        // Leer un solo producto por Id (Read)
        public async Task<Producto> GetProductoByIdAsync(int id)
        {
            await InitAsync();
            return await _connection.Table<Producto>().Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        // Insertar o Actualizar (Create / Update)
        public async Task<int> SaveProductoAsync(Producto producto)
        {
            await InitAsync();
            if (producto.Id != 0)
            {
                // Si el Id ya existe, actualiza el registro
                return await _connection.UpdateAsync(producto);
            }
            else
            {
                // Si el Id es 0, es un producto nuevo
                return await _connection.InsertAsync(producto);
            }
        }

        // Eliminar (Delete)
        public async Task<int> DeleteProductoAsync(Producto producto)
        {
            await InitAsync();
            return await _connection.DeleteAsync(producto);
        }
    }
}
