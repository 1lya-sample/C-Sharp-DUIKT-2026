class Competition
{
    private const int ArrowsToBuy = 3;

    private readonly Hunter first;
    private readonly Hunter second;
    private readonly Forest forest;
    private readonly int rounds;

    public Competition(Hunter first, Hunter second, Forest forest, int rounds)
    {
        this.first = first;
        this.second = second;
        this.forest = forest;
        this.rounds = rounds;
    }

    public void Start()
    {
        Console.WriteLine("Учасники змагання:");
        first.ShowInfo();
        second.ShowInfo();

        for (int round = 1; round <= rounds; round++)
        {
            Console.WriteLine();
            Console.WriteLine($"Раунд {round}");
            PlayTurn(first);
            PlayTurn(second);
        }

        Console.WriteLine();
        Console.WriteLine("Підсумки:");
        first.ShowInfo();
        second.ShowInfo();
        ShowWinner();
    }

    private void PlayTurn(Hunter hunter)
    {
        if (hunter.IsAlive && hunter.Arrows == 0)
        {
            hunter.BuyArrows(ArrowsToBuy);
        }

        hunter.Hunt(forest.FindAnimal());
    }

    private void ShowWinner()
    {
        if (first.Prey > second.Prey)
        {
            Console.WriteLine($"Переможець: {first.Name}");
        }
        else if (second.Prey > first.Prey)
        {
            Console.WriteLine($"Переможець: {second.Name}");
        }
        else
        {
            Console.WriteLine("Нічия: у мисливців однакова кількість здобичі.");
        }
    }
}
