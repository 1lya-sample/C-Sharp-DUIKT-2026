class User
{
    private readonly List<Book> rentedBooks = new List<Book>();

    public int Id { get; }
    public string Name { get; }
    public IReadOnlyList<Book> RentedBooks => rentedBooks;

    public User(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public bool HasBook(Book book)
    {
        return rentedBooks.Contains(book);
    }

    public void AddBook(Book book)
    {
        rentedBooks.Add(book);
    }

    public void RemoveBook(Book book)
    {
        rentedBooks.Remove(book);
    }

    public override string ToString()
    {
        return $"[{Id}] {Name}";
    }
}
