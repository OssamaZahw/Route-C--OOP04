

namespace ClassLibrary1
{
    public class StandardTicket : Ticket
    {
        private string _seatNumber;

        public StandardTicket (string movieName, decimal price, string seatNumber ) : base (movieName, price)
        {
            _seatNumber = seatNumber;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Seat: {_seatNumber} ";
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Seat: {_seatNumber}");
        }




    }
}
