using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public class Clothing : Product
    {
        public Clothing(string name, double price, string size, string material) : base(name, price)
        {
            Size = size;
            Material = material;
        }

        public string Size { get; set; }
        public string Material { get; set; }

        public override string GetProductDetails()
        {
            return base.GetProductDetails() + $", Material: {Material}, Size: {Size}";
        }
    }
}
