using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBuyalotApp.Models
{
    public class Cart
    { 
        public int ID { get; set; }
        public int ProductID { get; set; }
        public int UsersID { get; set; }
        public int Quantity { get; set; } = 1;

    }
}
