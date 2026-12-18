using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Forest forest = new Forest();
        Hunter hunter = new Hunter("Іван", 100, 30, 5);

        Console.WriteLine("Мисливець:");
        hunter.ShowInfo();

        while (true)
        {
            PrintMenu();

            switch (Console.ReadLine())
            {
                case "1":
                    hunter.Hunt(forest.FindAnimal());
                    break;
                case "2":
                    hunter.BuyArrows(ReadNumber($"Скільки стріл купити (ціна {Hunter.ArrowPrice} золота за стрілу): "));
                    break;
                case "3":
                    hunter.ShowInfo();
                    break;
                case "4":
                    StartCompetition(forest);
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Невідома дія.");
                    break;
            }
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Полювати");
        Console.WriteLine("2 - Купити стріли");
        Console.WriteLine("3 - Інформація про мисливця");
        Console.WriteLine("4 - Змагання мисливців");
        Console.WriteLine("0 - Вихід");
        Console.Write("Оберіть дію: ");
    }

    static int ReadNumber(string message)
    {
        Console.Write(message);
        int.TryParse(Console.ReadLine(), out int number);
        return number;
    }

    static void StartCompetition(Forest forest)
    {
        Hunter first = new Hunter("Петро", 100, 30, 5);
        Hunter second = new Hunter("Олена", 100, 30, 5);

        Competition competition = new Competition(first, second, forest, 10);
        competition.Start();
    }
}
