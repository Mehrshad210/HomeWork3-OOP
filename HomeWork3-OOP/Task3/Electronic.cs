using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public class Electronic : Product , Idiscountable
    {
        public Electronic(string name, double price, int warrantyPeriod) : base(name, price)
        {
            WarrantyPeriod = warrantyPeriod;
        }

        public int WarrantyPeriod { get; set; }

        public void ApplyDiscount(double percentage)
        {
            Price  = Price -  Price * (percentage / 100);
        }
        public override string GetProductDetails()
        {
            return base.GetProductDetails() + $", Warranty: {WarrantyPeriod} months";
        }
    }
}
