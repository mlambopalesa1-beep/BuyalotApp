using MyBuyalotApp.Service;
using MyBuyalotApp.Models;

namespace MyBuyalotApp.Views;

public partial class RegisterationPage : ContentPage
{
	private readonly DatabaseService _db;
	public RegisterationPage(DatabaseService db)
	{
		InitializeComponent();
		_db = db;
	}
    private async void OnRegisterClicked(object sender, EventArgs e)
	{
		var FullName = FullNameEntry.Text?.Trim();
		var EmailAddress = EmailAddressEntry.Text?.Trim();
		var Address = AddressEditor.Text?.Trim();
		var MobileNumber = MobileNumberEntry.Text?.Trim();
		var PasswordHash = PasswordEntry.Text;

		if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(EmailAddress) || string.IsNullOrWhiteSpace(PasswordHash))
		{
			await DisplayAlert("Error", "Please fill in all fields", "OK");
			return;		
		}
		if (string.IsNullOrWhiteSpace(FullName)||
			string.IsNullOrWhiteSpace(EmailAddress)||
			string.IsNullOrWhiteSpace(Address)||
			string.IsNullOrWhiteSpace(MobileNumber)||
			string.IsNullOrWhiteSpace(PasswordHash))
		{
			await DisplayAlert("Error", "please fill all fields", "OK");
			return;
		}
		if (await _db.EmailExistsAsync(EmailAddress))
		{
			await DisplayAlert("Error", "Email already registered", "OK");
			return;
		}
        var user = new Users
        {
            FullName = FullName,
            EmailAddress = EmailAddress,
            Address = Address, 
            MobileNumber = MobileNumber,
            PasswordHash = PasswordHash,
            Balance = 100m 
        };

        await _db.AddUserAsync(user);

        await DisplayAlert("Successful!", "Registration complete. Please login.", "OK");
        await Navigation.PopAsync();
    }
}