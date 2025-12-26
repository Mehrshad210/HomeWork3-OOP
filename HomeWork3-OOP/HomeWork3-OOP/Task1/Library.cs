namespace HomeWork3_OOP.Task1;

public class Library
{
    List<Book> books = new List<Book>();
    
    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine($"book {book.Title} added to the library");
    }

    public void BorrowBook(string name)
    {
        Book book = FindBook(name);
        if (book == null)
        {
            Console.WriteLine("nothing to Borrow!");
        }
        else
        {
            book.IsAvailable = false;
            Console.WriteLine($"you Borrow {book.Title} from this Library!");
        }
    }

    public void ReturnBook(string BookName)
    {
        Book book = FindBook(BookName);
        if (book == null)
        {
            Console.WriteLine($"this book {book.Title} not found in our Library");
            return;
        }

        if (book.IsAvailable == false)
        {
            book.IsAvailable = true;
            Console.WriteLine("tanks for returning the book! ");
        }
        else
        {
            Console.WriteLine($"the {book.Title} was not Borrowed at all!");
        }
    }

    public Book FindBook(string name)
    {
        foreach (var book in books)
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(name = book.Title))
            {
                return book;
            }
        }
        return null;
    }
}
