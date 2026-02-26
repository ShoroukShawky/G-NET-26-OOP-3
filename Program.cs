namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part01
            #region Q1
            // a)Composition ,because the parts cannot exist without the whole

            // b)Association , because they are connected but independent

            // c) Inheritance ,because Dog is a type of Animal

            // d) Aggregation ,because players can exist separately

            // e) Dependency , because it is temporary usage
            #endregion
            #region Q2
            // a)
            // - a child class in a different assembly CAN access it,
            //   but only through inheritance (inside the derived class)

            // - it can't be accessed from outside using an object instance

            // b)
            // protected internal:
            // accessible from:
            // - any class in the same assembly
            // - oR any derived class

            // private protected:
            // Accessible only:
            // - inside the same assembly
            // - only in derived classes

            // c)
            // sealed class:
            // - can't be inherited 

            // sealed method:
            // - must be inside an overridden method
            // - prevents further overriding in child classes


            // d)
            // yes, we can create an object using new
            // because sealed only prevents inheritance,it doesn't prevent object creation

            #endregion
            #endregion

            #region part02
            Cinema cinema = new Cinema("Galaxy");

            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Inception", 120, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Dune", 150, true);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n========= Statistics =========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine($"\nBooking Ref 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Booking Ref 2: {BookingHelper.GenerateBookingReference()}");

            Console.WriteLine($"\nGroup Discount (5 x 100 EGP): {BookingHelper.CalcGroupDiscount(5, 100)} EGP (10% off)");

            cinema.CloseCinema();
        }
        #endregion
    }
    }

