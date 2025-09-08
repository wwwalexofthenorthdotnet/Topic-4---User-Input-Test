namespace Topic_4___User_Input_Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName, name, pizzaTopping, itemName;
            int age;
            double price, discount, itemPrice;

            Console.Write("Enter Username: ");
            userName = Console.ReadLine();
            Console.Write("Username: " + userName);

            Console.WriteLine();
            Console.Write("Enter Age: ");
            Console.WriteLine(Int32.TryParse(Console.ReadLine(), out age));
            Console.WriteLine("Your Age is: " + age);
            Console.ReadLine();

            Console.Write("What is the Price? ");
            Double.TryParse(Console.ReadLine(), out price);
            Console.Write("What is your Discount? ");
            Double.TryParse(Console.ReadLine(), out discount);
            Console.WriteLine("The Price is: " + (price - (price * discount)).ToString("C"));
            Console.ReadLine();

            Console.Write("What is your Name? ");
            name = Console.ReadLine();
            Console.Write("What is your favourite pizza topping? ");
            pizzaTopping = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Hello " + name + " Your Favourite Topping is " + pizzaTopping + ". Wow That's mine too!");
            Console.ReadLine();

            Console.WriteLine();
            Console.Write("Enter Item Name ");
            itemName = Console.ReadLine();
            Console.Write("Enter Item Price ");
            Double.TryParse(Console.ReadLine(), out itemPrice);
            Console.WriteLine("The Cost of 3 " + itemName + "s is " + (itemPrice * 3) .ToString("C"));
            Console.ReadLine();

            Console.WriteLine();
            Console.Write("Enter Cicle Diameter ");
            Double.TryParse(Console.ReadLine(), out double diameter);
            Console.WriteLine("The radius of your circle is: " + (diameter / 2));
            Console.ReadLine();
        }
    }
}
