
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age) => (Name, Age) = (name, age);

    public override string ToString() => $"{Name} ({Age} лет)";
}

public class Bus
{
    private Person[] passengers = new Person[10];
    private int count = 0;

    public bool Add(Person p)
    {
        if (count >= passengers.Length)
        {
            return false;
        }
        passengers[count++] = p;
        Console.WriteLine($"Пассажир зашел");
        return true;
    }

    public bool Remove(int index)
    {
        if (index < 0 || index >= count) return false;
        for (int i = index; i < count - 1; i++)
        {
            passengers[i] = passengers[i + 1];
        }
        count--;
        Console.WriteLine($"\nПассажир вышел другой зашел");
        return true;
    }

    public bool Replace(int index, Person p)
    {
        if (index < 0 || index >= count)
        {
            return false;
        }
        passengers[index] = p;
        return true;
    }

    public void Print()
    {
        Console.WriteLine("\nПассажиры автобуса:");
        for (int i = 0; i < count; i++)
            Console.WriteLine($"{i + 1}. {passengers[i]}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Bus bus = new Bus();
        bus.Add(new Person("Анна", 25));
        bus.Add(new Person("Иван", 30));
        bus.Print();
        bus.Replace(0, new Person("Мария", 67));
        bus.Remove(1);
        bus.Print();
    }
}
