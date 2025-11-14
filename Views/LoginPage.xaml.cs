using MyBuyalotApp.Service;
using System.Net;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
using System.Transactions;

namespace MyBuyalotApp.Views;

public partial class LoginPage : ContentPage
{
	private readonly DatabaseService _db;
	public LoginPage(DatabaseService db)
	{
		InitializeComponent();
		_db = db;
	}

    private void InitializeComponent()
    {
        throw new NotImplementedException();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new RegistertionPage(_db));
    }
    private async Task OnLoginClicked(object sender, EventArgs e, Application App)
    {
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(e);
        ArgumentNullException.ThrowIfNull(App);
        var EmailAddress = EmailEnrty.Text?.Trim();
		var PasswordHash = PasswordEnrty.Text;

		if (EmailAddress == null || PasswordHash == null)
		{
			await DisplayAlert("Error", "Enter but emailAddress and PasswordHash", "OK");
			return;
		}
		
		var OK = await _db.AuthenticateUserAsync(EmailAddress, PasswordHash);
		if (OK)
		{
			await DisplayAlert("Login Failed", "Invaild credentials", "OK");
			return;
		}

        Navigation.Current.MainPage= new NavigationPage(new MainPage( _db, user.ID));
    }

}