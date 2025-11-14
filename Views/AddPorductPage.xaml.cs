using MyBuyalotApp.Service;
using MyBuyalotApp.View;

namespace MyBuyalotApp
{
    public partial class AddPorductPage : ContentPage
    {
        private readonly DatabaseService _db;
        public AddPorductPage(DatabaseService db)
        {
            InitializeComponent();
            _db = db;
        }
        private async void OnAddClicked(object sender, EventArgs e)
        {
            var pid = ProductIDEntry.Text?.Trim();
            var name = ProductNameEntry.Text?.Trim();
            var price = ProductPriceEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(pid) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(price))
            {
                await DisplayAlert("Error", "fill all fields", "OK");
                return;
            };
            await DisplayAlert("Saved", "Products Added", "okay");
            await Navigation.PopAsync();

        }
    }

}
