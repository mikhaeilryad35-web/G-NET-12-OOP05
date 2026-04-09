namespace ConsoleApp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            #region Q1
            /*
             * An interface in C# is a contract that defines a set of methods, properties, or events that a class must implement.
             * 
             * Interfaces help make code more flexible and maintainable.
             * 
             * Benefits:
             * Loose Coupling: Classes depend on abstraction instead of implementation.
                Polymorphism: Different classes can be used through the same interface.
                Easy Testing: Interfaces make mocking and unit testing easier.
                Code Reusability: Common behavior can be shared across unrelated classes.
                Multiple Inheritance Support: A class can implement multiple interfaces.
             * 
             */
            #endregion

            #region Q2
            /*
             * a)

            The problem is that both interfaces have a method with the same signature (Greet()). Currently,
            the class uses one public method to satisfy both interfaces,
            so both calls will print the same output:
            Hello / Ahlan

            b)

             interface IEnglishSpeaker
            {
                void Greet();
            }

            interface IArabicSpeaker
            {
                void Greet();
            }

            class Translator : IEnglishSpeaker, IArabicSpeaker
            {
                void IEnglishSpeaker.Greet()
                {
                    Console.WriteLine("Hello");
                }

                void IArabicSpeaker.Greet()
                {
                    Console.WriteLine("Ahlan");
                }
            }

            C)

             Translator t = new Translator();
            ((IEnglishSpeaker)t).Greet();
            ((IArabicSpeaker)t).Greet();
             */
            #endregion

            #region Q3
            /*
             Shallow Copy:
            Copies value types directly.
            Copies references only for reference types.
            Both objects share the same referenced object.

            Deep Copy:
            Creates a completely independent copy.
            Copies nested reference objects too.

            When to use:
            Shallow copy: when object contains only primitive/simple values.
            Deep copy: when full independence is required.

            Risk of shallow copy:
            If object has reference-type fields, changing nested data in copied object affects original.
             */
            #endregion

            #region Q4
            /*
             * output
              Dev - Testing
              QA - Testing
             */
            #endregion
            #endregion

            #region Part 2
            //Cinema cinema = new Cinema("Galaxy Cinema");
            //cinema.OpenCinema();

            //StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
            //VIPTicket t2 = new VIPTicket("Avengers", 200, true, 50);
            //IMAXTicket t3 = new IMAXTicket("Dune", 130, true);

            //t1.Book();
            //t2.Book();
            //t3.Book();

            //cinema.AddTicket(t1);
            //cinema.AddTicket(t2);
            //cinema.AddTicket(t3);

            //cinema.PrintAllTickets();

            //Console.WriteLine("\n--- Clone Test ---");
            //VIPTicket cloned = (VIPTicket)t2.Clone();
            //cloned.MovieName = "Interstellar";

            //Console.Write("Original : ");
            //t2.PrintDetails();

            //Console.Write("Clone    : ");
            //cloned.PrintDetails();

            //Console.WriteLine("\n--- After Cancellation ---");
            //t1.Cancel();
            //t1.PrintDetails();

            //Console.WriteLine();
            //BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });

            //cinema.CloseCinema();
        

            #endregion
        }
    }
}
