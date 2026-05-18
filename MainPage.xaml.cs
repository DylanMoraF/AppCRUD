using AppCRUD.Models;
using AppCRUD.Services;

namespace AppCRUD
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _dbService;
        private Producto _productoEnEdicion;

        public MainPage(DatabaseService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
        }

        // Se ejecuta automáticamente cada vez que la página vuelve a estar en pantalla
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarProductosAsync();
        }

        // Carga la lista de la base de datos y actualiza la UI
        private async Task CargarProductosAsync()
        {
            try
            {
                var productos = await _dbService.GetProductosAsync();
                ProductosCollection.ItemsSource = productos;

                // Mostrar u ocultar el estado vacío si no hay datos
                EmptyStateLabel.IsVisible = (productos == null || productos.Count == 0);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudieron cargar los datos: {ex.Message}", "OK");
            }
        }

        // Crear o Actualizar un producto
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // Validaciones básicas de entrada
            if (string.IsNullOrWhiteSpace(NombreEntry.Text))
            {
                await DisplayAlert("Campo Requerido", "Por favor ingresa un nombre para el producto.", "OK");
                return;
            }

            if (!decimal.TryParse(PrecioEntry.Text, out decimal precio) || precio < 0)
            {
                await DisplayAlert("Formato Incorrecto", "Por favor ingresa un precio válido.", "OK");
                return;
            }

            if (!int.TryParse(StockEntry.Text, out int stock) || stock < 0)
            {
                await DisplayAlert("Formato Incorrecto", "Por favor ingresa un stock válido.", "OK");
                return;
            }

            try
            {
                if (_productoEnEdicion == null)
                {
                    // MODO CREACIÓN
                    var nuevoProducto = new Producto
                    {
                        Nombre = NombreEntry.Text.Trim(),
                        Precio = precio,
                        Stock = stock
                    };
                    await _dbService.SaveProductoAsync(nuevoProducto);
                }
                else
                {
                    // MODO EDICIÓN
                    _productoEnEdicion.Nombre = NombreEntry.Text.Trim();
                    _productoEnEdicion.Precio = precio;
                    _productoEnEdicion.Stock = stock;

                    await _dbService.SaveProductoAsync(_productoEnEdicion);
                }

                // Limpiar formulario y recargar datos
                LimpiarFormulario();
                await CargarProductosAsync();

                string accion = _productoEnEdicion == null ? "creado" : "actualizado";
                await DisplayAlert("Éxito", $"Producto {accion} correctamente.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo guardar: {ex.Message}", "OK");
            }
        }

        // Captura el producto seleccionado de la lista y lo carga en el formulario
        private void OnEditClicked(object sender, EventArgs e)
        {
            var button = sender as ImageButton;
            var producto = button?.CommandParameter as Producto;

            if (producto != null)
            {
                _productoEnEdicion = producto;

                // Rellenar formulario
                NombreEntry.Text = producto.Nombre;
                PrecioEntry.Text = producto.Precio.ToString();
                StockEntry.Text = producto.Stock.ToString();

                // Cambiar estados de la interfaz
                FormTitleLabel.Text = "Editar Producto";
                SaveButton.Text = "Actualizar Producto";
                CancelButton.IsVisible = true;
            }
        }

        // Eliminar un producto con confirmación previa
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            var button = sender as ImageButton;
            var producto = button?.CommandParameter as Producto;

            if (producto != null)
            {
                bool confirmar = await DisplayAlert(
                    "Confirmar",
                    $"¿Estás seguro de que deseas eliminar el producto '{producto.Nombre}'?",
                    "Sí, eliminar",
                    "Cancelar");

                if (confirmar)
                {
                    try
                    {
                        await _dbService.DeleteProductoAsync(producto);
                        await CargarProductosAsync();

                        // Si eliminamos el producto que justo estábamos editando, limpiamos el formulario
                        if (_productoEnEdicion?.Id == producto.Id)
                        {
                            LimpiarFormulario();
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"No se pudo eliminar: {ex.Message}", "OK");
                    }
                }
            }
        }

        // Sale del modo edición y limpia campos
        private void OnCancelClicked(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        // Resetea los controles del formulario a su estado por defecto
        private void LimpiarFormulario()
        {
            _productoEnEdicion = null;
            NombreEntry.Text = string.Empty;
            PrecioEntry.Text = string.Empty;
            StockEntry.Text = string.Empty;

            FormTitleLabel.Text = "Agregar Nuevo Producto";
            SaveButton.Text = "Guardar Producto";
            CancelButton.IsVisible = false;
        }
    }
}

