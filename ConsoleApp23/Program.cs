using System;

namespace Assignment03
{
    class Program
    {
        static void Main(string[] args)
        {

            #region Q4 - Main Program

            Cinema cinema = new Cinema("Cinema City");

            Console.WriteLine("========== Cinema Opened ==========");
            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Inception", 120, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Dune", 180, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            Console.WriteLine("\n========== All Tickets ==========");
            cinema.PrintAllTickets();

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());

            Console.WriteLine("\n========== Cinema Closed ==========");
            cinema.CloseCinema();

            #endregion

        }

        #region Q1 - Relationship Types
        /*
        a) University and Departments → Composition
        b) Driver uses Car → Association
        c) Dog is an Animal → Inheritance
        d) Team has Players → Aggregation
        e) Method receives Logger parameter → Dependency
        */
        #endregion

        #region Q2 - Access Modifiers and Sealed
        /*
        a) Protected field:
        - Child class in different assembly can access it if it inherits the class.
        - Outside objects cannot access it.

        b) protected internal:
        - Accessible in same assembly OR by derived classes.

        private protected:
        - Accessible only in the same assembly AND in derived classes.

        c) sealed class:
        - Cannot be inherited.

        sealed method:
        - Cannot be overridden again in child classes.

        d) Yes, you can create an object from a sealed class using new.
        The only restriction is that no class can inherit from it.
        */
        #endregion

    }

    #region Q3 - Base Class Ticket

    class Ticket
    {
        private static int counter = 0;

        public string MovieName { get; set; }

        private decimal price;
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public int TicketId { get; }

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;

            counter++;
            TicketId = counter;
        }

        public decimal PriceAfterTax
        {
            get { return Price * 1.14m; }
        }

        public static int GetTotalTickets()
        {
            return counter;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax}";
        }
    }

    #endregion

    #region Q3a - StandardTicket

    class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movie, decimal price, string seat)
            : base(movie, price)
        {
            SeatNumber = seat;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Seat: {SeatNumber}";
        }
    }

    #endregion

    #region Q3b - VIPTicket

    class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }

        public decimal ServiceFee = 50;

        public VIPTicket(string movie, decimal price, bool lounge)
            : base(movie, price)
        {
            LoungeAccess = lounge;
        }

        public override string ToString()
        {
            string lounge = LoungeAccess ? "Yes" : "No";
            return base.ToString() + $" | Lounge: {lounge} | Service Fee: {ServiceFee} EGP";
        }
    }

    #endregion

    #region Q3c - IMAXTicket

    class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movie, decimal price, bool is3D)
            : base(movie, price)
        {
            Is3D = is3D;

            if (Is3D)
                Price += 30;
        }

        public override string ToString()
        {
            string text = Is3D ? "Yes" : "No";
            return base.ToString() + $" | IMAX 3D: {text}";
        }
    }

    #endregion

    #region Q3d - Projector

    class Projector
    {
        public void Start()
        {
            Console.WriteLine("Projector started.");
        }

        public void Stop()
        {
            Console.WriteLine("Projector stopped.");
        }
    }

    #endregion

    #region Q3e - Cinema

    class Cinema
    {
        public string CinemaName { get; set; }

        private Projector projector;

        private Ticket[] tickets = new Ticket[20];

        public Cinema(string name)
        {
            CinemaName = name;
            projector = new Projector();
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    break;
                }
            }
        }

        public void PrintAllTickets()
        {
            foreach (var t in tickets)
            {
                if (t != null)
                    Console.WriteLine(t);
            }
        }

        public void OpenCinema()
        {
            projector.Start();
        }

        public void CloseCinema()
        {
            projector.Stop();
        }
    }

    #endregion

}
