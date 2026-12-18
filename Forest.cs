class Forest
{
    private readonly Animal[] animals = { new Rabbit(), new Deer(), new Bear() };

    public Animal FindAnimal()
    {
        return animals[Random.Shared.Next(animals.Length)];
    }
}
