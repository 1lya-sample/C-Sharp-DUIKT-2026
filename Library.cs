class Library
{
    private readonly List<Book> books = new List<Book>();
    private readonly List<User> users = new List<User>();

    public void AddBook(Book book)
    {
        if (FindBook(book.Id) != null)
        {
            Console.WriteLine($"Помилка: книга з ідентифікатором {book.Id} вже існує.");
            return;
        }

        books.Add(book);
        Console.WriteLine($"Додано книгу {book}");
    }

    public void AddUser(User user)
    {
        if (FindUser(user.Id) != null)
        {
            Console.WriteLine($"Помилка: користувач з ідентифікатором {user.Id} вже існує.");
            return;
        }

        users.Add(user);
        Console.WriteLine($"Додано користувача {user}");
    }

    public void RentBook(int userId, int bookId)
    {
        Console.Write($"Видача книги {bookId} користувачу {userId}: ");

        User? user = FindUser(userId);
        Book? book = FindBook(bookId);

        if (user == null)
        {
            Console.WriteLine("помилка, користувача не знайдено.");
        }
        else if (book == null)
        {
            Console.WriteLine("помилка, книгу не знайдено.");
        }
        else if (!book.IsAvailable)
        {
            Console.WriteLine("помилка, книга вже в оренді.");
        }
        else
        {
            book.MarkAsRented();
            user.AddBook(book);
            Console.WriteLine($"успішно, книгу {book} отримує {user.Name}.");
        }
    }

    public void ReturnBook(int userId, int bookId)
    {
        Console.Write($"Повернення книги {bookId} користувачем {userId}: ");

        User? user = FindUser(userId);
        Book? book = FindBook(bookId);

        if (user == null)
        {
            Console.WriteLine("помилка, користувача не знайдено.");
        }
        else if (book == null)
        {
            Console.WriteLine("помилка, книгу не знайдено.");
        }
        else if (!user.HasBook(book))
        {
            Console.WriteLine("помилка, цей користувач не орендував цю книгу.");
        }
        else
        {
            user.RemoveBook(book);
            book.MarkAsAvailable();
            Console.WriteLine($"успішно, книгу {book} повертає {user.Name}.");
        }
    }

    public void ShowBookAvailability(int bookId)
    {
        Book? book = FindBook(bookId);

        if (book == null)
        {
            Console.WriteLine($"Книгу {bookId} не знайдено.");
            return;
        }

        string status = book.IsAvailable ? "доступна" : "в оренді";
        Console.WriteLine($"Книга {book} {status}.");
    }

    public void ShowAllBooks()
    {
        Console.WriteLine("Усі книги:");

        foreach (Book book in books)
        {
            string status = book.IsAvailable ? "доступна" : "в оренді";
            Console.WriteLine($"  {book} - {status}");
        }
    }

    public void ShowAvailableBooks()
    {
        Console.WriteLine("Доступні книги:");

        List<Book> availableBooks = books.Where(book => book.IsAvailable).ToList();

        if (availableBooks.Count == 0)
        {
            Console.WriteLine("  немає");
            return;
        }

        foreach (Book book in availableBooks)
        {
            Console.WriteLine($"  {book}");
        }
    }

    public void ShowRentedBooks()
    {
        Console.WriteLine("Книги в оренді:");

        bool hasRentedBooks = false;

        foreach (User user in users)
        {
            foreach (Book book in user.RentedBooks)
            {
                Console.WriteLine($"  {book} - у користувача {user.Name}");
                hasRentedBooks = true;
            }
        }

        if (!hasRentedBooks)
        {
            Console.WriteLine("  немає");
        }
    }

    public void ShowUsers()
    {
        Console.WriteLine("Користувачі:");

        foreach (User user in users)
        {
            string rentedBooks = user.RentedBooks.Count == 0 ? "немає" : string.Join(", ", user.RentedBooks);
            Console.WriteLine($"  {user}, орендовані книги: {rentedBooks}");
        }
    }

    private Book? FindBook(int id)
    {
        return books.FirstOrDefault(book => book.Id == id);
    }

    private User? FindUser(int id)
    {
        return users.FirstOrDefault(user => user.Id == id);
    }
}
