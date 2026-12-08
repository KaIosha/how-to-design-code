namespace FavorCompositionOverInhertance_After;

class Program
{
    static void Main(string[] args)
    {
        var choice = 0;
        var pizza = new Pizza();
        do
        {
            Console.Clear();
            choice = int.Parse(Console.ReadLine());
            ITopping topping = null;
            switch (choice)
            { 
                case 1:
                    topping = new Tomato();

                    break;
                case 2:
                    topping = new Chicken();
                    break;
                case 3:
                    topping = new Cheese();
                    break;
                case 4:
                    topping = new BlackOlives();
                    break;
                case 5:
                    topping = new GreenPeppers();
                    break;

            }
            if (topping != null)
            {
                pizza.AddTopping(topping);
                Console.WriteLine("Press Any key to continue...");
            }
            Console.ReadLine();

        } while (choice != 0);
        Console.WriteLine(pizza);
        Console.ReadKey();

    }
}

class Pizza
{
    public virtual decimal Price => 10.0m;

    public List<ITopping> Toppings { get; private set;} = new List<ITopping>();

    public void AddTopping(ITopping topping)
    {
        Toppings.Add(topping);
    }

    private decimal CalculatePrice()
    {
        return Price + Toppings.Sum(t => t.Price);
    }

    public override string ToString()
    {
      var output = $"Pizza - {Price.ToString("C")}";
        foreach(var topping in Toppings)
        {
            output += $", {topping.Title} - {topping.Price.ToString("C")}";
        }
        output += $", Total Price: {CalculatePrice().ToString("C")}";
        return output;
    }
}

public interface ITopping
{
    string Title { get; }
    decimal Price { get; }
}

public class Tomato : ITopping
{
    public string Title  => nameof(Tomato);

    public decimal Price => 3m;
}

public class Chicken : ITopping
{
    public string Title => nameof(Chicken);

    public decimal Price => 5m;
}

public class Cheese : ITopping
{
    public string Title => nameof(Cheese);

    public decimal Price => 2m;
}

public class BlackOlives : ITopping
{
    public string Title => nameof(BlackOlives);

    public decimal Price => 3m;
}
public class GreenPeppers : ITopping
{
    public string Title => nameof(GreenPeppers);

    public decimal Price => 1m;
}



