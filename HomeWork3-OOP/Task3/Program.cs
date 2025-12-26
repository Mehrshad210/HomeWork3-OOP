namespace Task3
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<Product> products = new List<Product>();

            Electronic laptop = new Electronic("Laptop", 30000, 24);
            Clothing tshirt = new Clothing("T-Shirt", 500, "L", "Cotton");


            Console.WriteLine("#######################3333333333333333333");

            laptop.ApplyDiscount(10);

            products.Add(laptop);
            products.Add(tshirt);
            Console.WriteLine("show products info:");
            foreach (Product product in products)
            {
                Console.WriteLine(product.GetProductDetails());
            }
        }
    }
}
