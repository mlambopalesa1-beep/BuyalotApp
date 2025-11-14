using MyBuyalotApp.Models;
using MyBuyalotApp.Service;

namespace MyBuyalotApp.Views;

public partial class ViewProduuctPage : ContentPage
{
	private readonly DatabaseService _db;
	private readonly int _id;
	public ViewProduuctPage(DatabaseService db, int _userID)
	{
		InitializeComponent();
		_db = db;
		_id = _userID;
	}

    public ViewProduuctPage(DatabaseService db, int userID)
    {
    }

    protected override async void OnAppering()
	{
		base.OnAppearing();
		var Products = await _db.Products;
		ProductList.ItemsSource = Products;
	}
	private async void OnAddToCartClicked(object sender, EventArgs e)
	{
		if (sender is Button btn && btn.CommandParameter is int id)
		{
			await _db.AddCartAsync();
			await DisplayAlert("Success", $"{product.Name} added to cart", "OK");
		}
	}
    private void OnItemLayout(object sender, SelectedItemChangedEventArgs e)
    {
        ((ListView)sender).SelectedItem = null;

    }
}