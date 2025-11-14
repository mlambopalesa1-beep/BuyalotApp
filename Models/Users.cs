using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyBuyalotApp.Models
{
    public class Users
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        [MaxLength(100)]
        public string EmailAddress { get; set; } = "";
        public string Address { get; set; } = "";
        public string MobileNumber { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public decimal Balance { get; set; } = 0m;

    }
}
