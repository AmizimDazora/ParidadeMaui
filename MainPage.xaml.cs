using ParidadeMaui.Resources.ViewModels;
namespace ParidadeMaui
{
    public partial class MainPage : ContentPage
    {
        private readonly Resources.ViewModels.MainViewModel _viewModel;
        public MainPage()
        {
            InitializeComponent();
            _viewModel = new Resources.ViewModels.MainViewModel();

            this.BindingContext = _viewModel;
        }
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            _viewModel.PerformSearch(e.NewTextValue);
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Item selectedItem)
                return;

            var navigationParameter = new Dictionary<string, object>
            {
                { "Item", selectedItem }
            };

            await Shell.Current.GoToAsync("ItemDetailsPage", navigationParameter);
        }

    }

}