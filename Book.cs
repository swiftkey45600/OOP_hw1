public class Book
{
    private double _price;
    private int _stock;
    private string _isbn;
    private string _author;
    private string _title;

    public double Price
    {
        get => _price;
        private set
        {
            if (value < 0) throw new ArgumentOutOfRangeException("Negative price");
            _price = value;
        }
    }
    public int Stock
    {
        get => _stock;
        private set
        {
            if (value < 0) throw new ArgumentOutOfRangeException("Negative stock");
            _stock = value;
        }
    }

    public string Isbn
    {
        get => _isbn;
        private set
        {
            _isbn = value;
        }
    }
    public string Author
    {
        get => _author;
        private set
        {
            _author = value;
        }
    }
    public string Title
    {
        get => _title;
        private set
        {
            _title = value;
        }
    }
    public bool IsAvailable => Stock > 0;


    public Book(string isbn, string title, string author, double price, int stock)
    {
        Isbn = isbn;
        Title = title;
        Author = author;
        Price = price;
        Stock = stock;
    }
    public void Rent()
    {
        if (!IsAvailable)
            throw new InvalidOperationException("No books here");
        Stock--;
    }
    public void Return()
    {
        Stock++;
    }
    public void Reprice(double newPrice)
    {
        Price = newPrice;
    }
    public void Rename(string newTitle)
    {
        Title = newTitle;
    }
    public override string ToString()
    {
        return $"{Isbn} | {Title} | {Author} | {Price:0.00} | stock={Stock}";
    }
}