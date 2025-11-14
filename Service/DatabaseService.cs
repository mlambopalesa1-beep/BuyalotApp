using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyBuyalotApp.Models;
{
    
}

namespace MyBuyalotApp.Service
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;

        public DatabaseService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            InitializeAsync().SafeFireAndForget(false);
        }

        private async Task InitializeAsync()
        {
            await _db.CreateTableAsync<Users>();
            await _db.CreateTableAsync<Products>();
            await _db.CreateTableAsync<Cart>();
        }

        public Task<Users> GetUserByEmailAsync(string email) =>
            _db.Table<Users>().Where(u => u.EmailAddress.ToLower() == email.ToLower()).FirstOrDefaultAsync();

        public async Task<bool> EmailExistsAsync(string email)
        {
            var u = await GetUserByEmailAsync(email);
            return u != null;
        }

        public Task<int> AddUserAsync(Users user) => _db.InsertAsync(user);

        public Task<Users> AuthenticateUserAsync(string email, string password)
        {
            return _db.Table<Users>()
                .Where(u => u.EmailAddress.ToLower() == email.ToLower() && u.PasswordHash == password)
                .FirstOrDefaultAsync();
        }

        public Task<Users> GetUserByIdAsync(int id) =>
            _db.Table<Users>().Where(u => u.Id == id).FirstOrDefaultAsync();

        public Task<int> AddProductAsync(Products p) => _db.InsertAsync(p);
        public Task<List<Products>> GetAllProductsAsync() => _db.Table<Products>().ToListAsync();
        public Task<int> DeleteProductAsync(Products p) => _db.DeleteAsync(p);

        public Task<int> AddCartAsync(Cart item) => _db.InsertAsync(item);
        public Task<List<Cart>> GetCartForUserAsync(int userId) =>
            _db.Table<Cart>().Where(c => c.UsersID == userId).ToListAsync();
        public Task<int> RemoveCartAsync(Cart item) => _db.DeleteAsync(item);

    }

    static class TaskExtensionMethods
    {
        public static void SafeFireAndForget(this Task task, bool returnToCallingContext);
    }
}
