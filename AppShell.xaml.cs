namespace ParidadeMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ItemDetailsPage), typeof(ItemDetailsPage));
        }
    }
}
