abstract class Animal
{
    public abstract string Name { get; }
    public abstract int Reward { get; }
    public abstract int Damage { get; }
    public abstract int HitChance { get; }

    public bool IsHit()
    {
        return Random.Shared.Next(100) < HitChance;
    }
}

class Rabbit : Animal
{
    public override string Name => "заєць";
    public override int Reward => 10;
    public override int Damage => 5;
    public override int HitChance => 70;
}

class Deer : Animal
{
    public override string Name => "олень";
    public override int Reward => 25;
    public override int Damage => 10;
    public override int HitChance => 50;
}

class Bear : Animal
{
    public override string Name => "ведмідь";
    public override int Reward => 60;
    public override int Damage => 20;
    public override int HitChance => 30;
}
