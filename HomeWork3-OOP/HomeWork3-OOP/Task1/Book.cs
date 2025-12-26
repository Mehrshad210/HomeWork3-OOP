namespace HomeWork3_OOP.Task1;

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }

    public int ISBN { get; set; }
    public bool IsAvailable { get; set; }

    public Book(string title, string author, int isbn, bool isAvailable)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        IsAvailable = true;
    }
}