using ParidadeMaui.Resources.ViewModels;
namespace ParidadeMaui;

 [QueryProperty(nameof(SelectedItem), "Item")]
    public partial class ItemDetailsPage : ContentPage
    {
        private Item _selectedItem;

        public Item SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                this.BindingContext = _selectedItem;
            }
        }

        public ItemDetailsPage()
        {
            InitializeComponent();
        }
    }