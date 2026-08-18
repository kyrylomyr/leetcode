namespace AnimalShelter;

public abstract record Animal(string Name);

public sealed record Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }
}

public sealed record Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }
}

public sealed class AnimalShelter
{
    private readonly LinkedList<ShelterRecord> dogs = new LinkedList<ShelterRecord>();
    private readonly LinkedList<ShelterRecord> cats = new LinkedList<ShelterRecord>();

    private int id = 0;

    public void Register(Animal animal)
    {
        var record = new ShelterRecord(animal, id++);

        if (animal is Dog)
        {
            dogs.AddLast(record);
        }
        else if (animal is Cat)
        {
            cats.AddLast(record);
        }
    }

    public T? TakeHome<T>() where T : Animal
    {
        ShelterRecord? record;
        if (typeof(T) == typeof(Dog))
        {
            record = dogs.FirstOrDefault();
        }
        else if (typeof(T) == typeof(Cat))
        {
            record = cats.FirstOrDefault();
        }
        else
        {
            var records = new[] { dogs.FirstOrDefault(), cats.FirstOrDefault() };
            record = records.Where(r => r != null)
                            .OrderBy(r => r!.Id)
                            .FirstOrDefault();
        }

        Unregister(record);
        return record?.Animal as T;
    }

    private Animal? Unregister(ShelterRecord? record)
    {
        if (record == null)
        {
            return null;
        }

        if (record.Animal is Dog)
        {
            dogs.Remove(record);
        }
        else if (record.Animal is Cat)
        {
            cats.Remove(record);
        }

        return record.Animal;
    }

    private record ShelterRecord(Animal Animal, int Id);
}