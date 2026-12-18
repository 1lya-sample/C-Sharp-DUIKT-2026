using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Library library = new Library();

        Title("Наповнення бібліотеки");
        library.AddBook(new Book(1, "Кобзар", "Тарас Шевченко"));
        library.AddBook(new Book(2, "Лісова пісня", "Леся Українка"));
        library.AddBook(new Book(3, "Тигролови", "Іван Багряний"));
        library.AddBook(new Book(4, "Захар Беркут", "Іван Франко"));
        library.AddBook(new Book(1, "Інша книга", "Невідомий автор"));
        library.AddUser(new User(1, "Олександр"));
        library.AddUser(new User(2, "Марія"));
        library.AddUser(new User(1, "Дублікат"));

        Title("Початковий стан");
        library.ShowAllBooks();
        library.ShowUsers();

        Title("Перегляд доступних книг");
        library.ShowAvailableBooks();

        Title("Видача книг");
        library.RentBook(1, 1);
        library.RentBook(1, 3);
        library.RentBook(2, 1);
        library.RentBook(2, 99);
        library.RentBook(99, 2);

        Title("Стан після видачі");
        library.ShowAvailableBooks();
        library.ShowRentedBooks();
        library.ShowUsers();

        Title("Повернення книг");
        library.ReturnBook(2, 1);
        library.ReturnBook(1, 2);
        library.ReturnBook(1, 1);
        library.ShowBookAvailability(1);

        Title("Повторна видача");
        library.RentBook(2, 1);
        library.ShowBookAvailability(1);

        Title("Підсумок");
        library.ShowAllBooks();
        library.ShowAvailableBooks();
        library.ShowRentedBooks();
        library.ShowUsers();
    }

    static void Title(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"===== {text} =====");
    }
}
