using AppCRUD.Services;

namespace AppCRUD
{
    public partial class App : Application
    {
        // Propiedad estática global para acceder a la base de datos de manera segura
        private static DatabaseService _database;
        public static DatabaseService Database
        {
            get
            {
                if (_database == null)
                {
                    _database = new DatabaseService();
                }
                return _database;
            }
        }

        // Constructor que pasa la base de datos estática para solucionar el error del subrayado rojo
        public App()
        {
            InitializeComponent();

            // Le pasamos la propiedad estática 'Database' al constructor de tu MainPage
            MainPage = new MainPage(Database);
        }

        // Configuramos la ventana para que use directamente nuestra MainPage
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(MainPage);
        }
    }
}