

namespace ClassLibrary1
{
    public class VIPTicket : Ticket
    {
        private bool _loungeAccess;
        private decimal _serviceFee = 50;

        public VIPTicket (string movieName, decimal price, bool loungeAccess) : base (movieName, price)
        {
            _loungeAccess = loungeAccess;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Lounge Access: {(_loungeAccess ? "Yes" : "no")} | Service Fee: {_serviceFee} EGP";
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge Access: {(_loungeAccess ? "Yes" : "no")} | Service Fee: {_serviceFee} EGP");
        }




    }
}
