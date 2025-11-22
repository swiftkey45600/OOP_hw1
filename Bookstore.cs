public class BookStore
{
    public Catalog Catalog { get; private set; }

    public BookStore(Catalog catalog)
    {
        Catalog = catalog ?? throw new ArgumentNullException("null catalog");
    }

    public void Rent(string isbn)
    {
        Catalog[isbn].Rent();
    }
    public void Return(string isbn)
    {
        Catalog[isbn].Return();
    }
    public void SetPrice(string isbn, double price)
    {
        Catalog[isbn].Reprice(price);
    }
    public void PrintCatalog()
    {
        foreach (var book in Catalog.All())
        {
            Console.WriteLine(book.ToString());
        }
    }

}