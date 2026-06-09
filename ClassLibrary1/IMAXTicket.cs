

namespace ClassLibrary1
{
    public class IMAXTicket : Ticket
    {
        private bool _is3D ;

        public IMAXTicket(string movieName, decimal price, bool is3D) : base (movieName, price)
        {
            _is3D = is3D ;

            if (_is3D) Price += 30m;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | IMAX 3D: {(_is3D ? "Yes":"No")}";
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"IMAX 3D: {(_is3D ? "Yes" : "No")}");
        }


    }
}
