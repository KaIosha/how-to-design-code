namespace FavorCompositionOverInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var choice = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("Select a pizza type:");
                Console.WriteLine("1. Mexican");
                Console.WriteLine("2. Chicken");
                Console.WriteLine("3. Veggie");
                Console.WriteLine("0. Exit");

                choice = int.Parse(Console.ReadLine());
                if (choice >= 1 && choice <= 3)
                {
                    var pizza = CreatePizza(choice);
                    Console.WriteLine(pizza);
                    Console.WriteLine("Press Any key to continue...");
                    Console.ReadLine();
                }


            } while (choice != 0);


        }
        private static Pizza CreatePizza(int choice)
        {
            Pizza pizza = null!;
            switch (choice)
            {
                case 1:
                    pizza = new Mexican();
                    break;
                case 2:
                    pizza = new Chicken();
                    break;
                case 3:
                    pizza = new Veggie();
                    break;
                default:
                    break;
            }
            return pizza;
        }
    }

    class Pizza
    {
        public virtual string Title => $"{nameof(Pizza)}";
        public virtual decimal Price => 10.0m;
        public override string ToString()
        {
            return $"{Title} - {Price.ToString("C")}";
        }
    }

    class Mexican : Pizza
    {
        public override string Title => $"{nameof(Mexican)} {nameof(Pizza)}";
        public override decimal Price => base.Price + 5.0m;
    }

    class Chicken : Pizza
    {
        public override string Title => $"{nameof(Chicken)} {nameof(Pizza)}";
        public override decimal Price => base.Price + 3.0m;
    }

    class Veggie : Pizza
    {
        public override string Title => $"{nameof(Veggie)} {nameof(Pizza)}";
        public override decimal Price => base.Price + 2.0m;
    }
}
