
namespace ClassLibrary1
{
    public class Ticket
    {

        private static int _ticketCounter = 0;

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }




        public string MovieName
        {
            get;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    field = value;
                }
            }
        }

        public decimal Price
        {
            get;
            set
            {
                if (value > 0)
                {
                    field = value;
                }
            }
        }

        public int TicketId { get; }

        public Ticket(string movieName, decimal price)
        {
            TicketId = ++_ticketCounter;

            MovieName = movieName;
            Price = price;

        }

        public decimal PriceAfterTax
        {
            get => Price * 1.14m;
        }



        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP");
        }

        public void SetPrice(decimal price)
        {
            Price = price;
            Console.WriteLine($"The price of ticket#{TicketId} is now {Price}");
        }

        public void SetPrice(decimal price, decimal multiplier)
        {
            Price = price * multiplier;
            Console.WriteLine($"The price of ticket#{TicketId} is now {Price}");
        }








    }
}
