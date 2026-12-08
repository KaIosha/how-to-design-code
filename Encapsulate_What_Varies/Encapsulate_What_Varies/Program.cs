namespace Encapsulate_What_Varies;

class Program
{
    static void Main(string[] args)
    {
        Pizza pizza = Pizza.Order(PizzaConstants.Veggie);
        Console.WriteLine(pizza);
    }
}

class Pizza
{ 
    public virtual string Title =>$"{nameof(Pizza)}";
    public virtual decimal Price => 10.0m;


    public static Pizza Create(string type)
    {
        Pizza pizza;
        switch (type)
        {
            case PizzaConstants.Cheese:
                pizza = new CheesePizza();
                break;
            case PizzaConstants.Chicken:
                pizza = new ChickenPizza();
                break;
            case PizzaConstants.Veggie:
                pizza = new VeggiePizza();
                break;
            default:
                throw new ArgumentException("Invalid pizza type");
        }
        return pizza;
    }

    public static Pizza Order(string type)
    {
        Pizza pizza = Create(type);
        Prepare();
        Cook();
        Cut();
        return pizza;
    }

    private static void Prepare()
    {
        Console.WriteLine("Preparing pizza...");
        Thread.Sleep(2000);
        Console.WriteLine("completed");
    }

    private static void Cook()
    {
        Console.WriteLine("Cooking pizza...");
        Thread.Sleep(2000);
        Console.WriteLine("completed");
    }

    private static void Cut()
    {
        Console.WriteLine("Cutting pizza...");
        Thread.Sleep(2000);
        Console.WriteLine("completed");
    }

    public override string ToString()
    {
        return $"{Title} - {Price}";
    }
}

class CheesePizza : Pizza
{
    public override string Title => $"{base.Title} {nameof(CheesePizza)}";
    public override decimal Price => 12.0m;
}

class ChickenPizza : Pizza
{
    public override string Title => $"{base.Title} {nameof(ChickenPizza)}";
    public override decimal Price => 15.0m;
}

class VeggiePizza : Pizza
{
    public override string Title => $"{base.Title} {nameof(VeggiePizza)}";
    public override decimal Price => 20.0m;
}
