class Hunter
{
    public const int ArrowPrice = 5;

    public string Name { get; }
    public int Health { get; private set; }
    public int Gold { get; private set; }
    public int Arrows { get; private set; }
    public int Prey { get; private set; }
    public bool IsAlive => Health > 0;

    public Hunter(string name, int health, int gold, int arrows)
    {
        Name = name;
        Health = health;
        Gold = gold;
        Arrows = arrows;
    }

    public void Hunt(Animal animal)
    {
        if (!IsAlive)
        {
            Console.WriteLine($"{Name}: не може полювати, здоров'я закінчилося.");
            return;
        }

        if (Arrows == 0)
        {
            Console.WriteLine($"{Name}: не може полювати, стріли закінчилися.");
            return;
        }

        Arrows--;

        if (animal.IsHit())
        {
            Prey++;
            Gold += animal.Reward;
            Console.WriteLine($"{Name}: влучання, звір - {animal.Name}. Здобич +1, золото +{animal.Reward}.");
        }
        else
        {
            TakeDamage(animal.Damage);
            Console.WriteLine($"{Name}: промах, звір - {animal.Name}. Здоров'я -{animal.Damage}.");
        }
    }

    public void BuyArrows(int count)
    {
        if (count <= 0)
        {
            Console.WriteLine("Кількість стріл має бути додатною.");
            return;
        }

        int cost = count * ArrowPrice;

        if (Gold < cost)
        {
            Console.WriteLine($"{Name}: недостатньо золота. Потрібно {cost}, є {Gold}.");
            return;
        }

        Gold -= cost;
        Arrows += count;
        Console.WriteLine($"{Name}: стріли +{count}, золото -{cost}.");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"{Name}: здоров'я {Health}, золото {Gold}, стріли {Arrows}, здобич {Prey}");
    }

    private void TakeDamage(int damage)
    {
        Health = Math.Max(0, Health - damage);
    }
}
