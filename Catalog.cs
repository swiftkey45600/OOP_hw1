public class Catalog
{
    private Dictionary<string, Book> _items;
    private List<string> _order;

    public IReadOnlyCollection<Book> Books
    {
        get
        {
            var books = _order.Select(isbn => _items[isbn]).ToList();
            return books.AsReadOnly();
        }
    }
    public Catalog()
    {
        _items = new Dictionary<string, Book>();
        _order = new List<string>();
    }
    public int Count => _order.Count;
    public void Add(Book book)
    {
        if (_items.ContainsKey(book.Isbn))
            throw new ArgumentException($"'{book.Isbn}' already exists");

        _items.Add(book.Isbn, book);
        _order.Add(book.Isbn);
    }
    public bool Remove(string isbn)
    {
        if (_items.ContainsKey(isbn))
        {
            _items.Remove(isbn);
            _order.Remove(isbn);
            return true;
        }
        return false;
    }
    public bool Contains(string isbn)
    {
        return _items.ContainsKey(isbn);
    }
    public IEnumerable<Book> All()
    {
        var result = new List<Book>();
        foreach (string isbn in _order)
        {
            result.Add(_items[isbn]);
        }
        return result;
    }
    public Book this[string isbn]
    {
        get
        {
            if (Contains(isbn)) return _items[isbn];
            throw new KeyNotFoundException($"'{isbn}' was not found");
        }
    }
    public Book this[int index]
    {
        get
        {
            if (index < 0 || index >= _order.Count) throw new IndexOutOfRangeException($"{index} out of range");
            return _items[_order[index]];
        }
    }
    public Book this[(string author, int index) key]
    {
        get
        {
            var booksByAuthor = _order.Select(isbn => _items[isbn]).Where(book => book.Author.Equals(key.author, StringComparison.OrdinalIgnoreCase)).ToList();
            if (key.index < 0 || key.index >= booksByAuthor.Count)
                throw new IndexOutOfRangeException($"index out of range");
            return booksByAuthor[key.index];
        }
    }
}