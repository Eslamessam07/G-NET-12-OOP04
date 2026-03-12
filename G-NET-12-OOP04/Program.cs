#region Part1 Q1
// Static binding happens at compile time.
// The compiler decides which method will be called based on the reference type.
// It usually happens with method overloading or method hiding.

// Dynamic binding happens at runtime.
// The program decides which method will run depending on the actual object type.
// It usually happens with virtual methods and method overriding.
#endregion


#region Q2
// Method Overloading:
// It means having multiple methods with the same name but different parameters.
// It happens in the same class and the compiler decides which method to call.
// Example: Add(int a, int b) and Add(int a, int b, int c).

// Method Overriding:
// It happens when a child class provides its own implementation
// for a method that already exists in the parent class.
// The parent method must be marked as virtual and the child uses override.
// The decision happens at runtime.
#endregion


#region Q3
// The main keywords used in method overriding are:

// virtual:
// Used in the parent class to allow a method to be overridden in child classes.

// override:
// Used in the child class to provide a new implementation of the parent method.

// base:
// Used in the child class to call the parent class version of the method if needed.
// Used to call the parent class implementation from the child class.
#endregion


#region Part2
namespace G_NET_12_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("CinemaX");

            cinema.OpenCinema();

            Console.WriteLine("\n========== SetPrice Test ==========");

            StandardTicket t1 = new StandardTicket("Inception", 120, "A-5");

            t1.SetPrice(150);
            t1.SetPrice(100, 1.5m);

            VIPTicket t2 = new VIPTicket("Avengers", 200, true, 50);
            IMAXTicket t3 = new IMAXTicket("Dune", 180, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            ProcessTicket(t2);

            cinema.CloseCinema();
        }

        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("\n========== Process Single Ticket ==========");
            t.PrintTicket();

        }
    }
}
#endregion