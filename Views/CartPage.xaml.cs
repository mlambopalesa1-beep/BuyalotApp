using MyBuyalotApp.Service;
using MyBuyalotApp.Models;

namespace MyBuyalotApp.Views;

public partial class CartPage : ContentPage
{
	private readonly DatabaseService;
	private readonly int _userID;
    public void ViewCartPage(DatabaseService db, int userID)
    {
        InitializeComponent();
        _db	= db;
        _userID = userID;
    }

    private void InitializeComponent()
    {
        throw new NotImplementedException();
    }

	private void OnRemoveClicked(object sender, EventArgs e)
	{
		_db.Remove(this);
        CartList.ItemSource = null;
        CartList.ItemSource = _db.RemoveCartAsync;
	}
    public Task<List<Cart>> GetCartForUserAsync(int userId)
    {
        return Table<Cart>().Where(c => c.Users == userId).ToListAsync();
    }
}
