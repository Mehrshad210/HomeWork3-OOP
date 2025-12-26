namespace Task3;

public class Product
{
    public Product(string name, double price)
    {
        Name = name;
        Price = price;
        OriginalPrice = price;
    }

    public double OriginalPrice { get;  set; }
    public string Name { get; set; }

    public double Price { get; set; }

    public virtual string GetProductDetails()
    {
        if (Price < OriginalPrice)
        {
            return $"Name: {Name}, Price: {OriginalPrice} after percentage => {Price}";
        }

        return $"Name: {Name}, Price: {Price}";
    }
}