using MyBuyalotApp.Service;
using System.Runtime.InteropServices.ComTypes;
using System.Threading.Tasks;

namespace MyBuyalotApp.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _db;
        private readonly int _userID;

        public MainPage(DatabaseService db, int userID)
        {
            InitializeComponent();
            _db = db;
            _userID = userID;

            WelcomeLabel.Text = $"Welcome, {u.FullName}";
        }

        private async void OnAddProduct(object sender, EventArgs e) =>
            await Navigation.PushAsync(new AddPorductPage(_db));
        private async void OnViewProducts(object sender, EventArgs e) =>
            await Navigation.PushAsync(new ViewProduuctPage(_db, _userID));
        async void OnViewCart(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CartPage(_db, _userID));
        }

        void OnLogout(object sender, EventArgs e)
        {
            CurrentItemChangedEventArgs.MainPage = new NavigationPage(new LoginPage(_db);
        }
    }
}
