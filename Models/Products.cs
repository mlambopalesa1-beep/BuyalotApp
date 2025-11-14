using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBuyalotApp.Models
{
    public class Products
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int ID { get; set; }
        public string ProductID { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string ProductType { get; set; } = ""; 
        public decimal ProductPrice { get; set; }
    }
}
