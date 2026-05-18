using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AppCRUD.Models
{
    [Table("Productos")] // Define el nombre de la tabla
    public class Producto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, MaxLength(100)]
        public string Nombre { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }
    }
}
