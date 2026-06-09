

namespace ClassLibrary1
{
    public class Cinema
    {
        public string CinemaName { get; set; }

        private Projector _projector = new Projector();

        private Ticket[] _tickets = new Ticket[20];

        public Cinema (string cinemaName)
        {
            CinemaName = cinemaName;
        }

        
        
        

        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < _tickets.Length)
                {
                    return _tickets[index];
                }
                else
                {
                    return null;
                }
            }
            set
            {
                if (index >= 0 && index < _tickets.Length)
                {
                    _tickets[index] = value;
                }
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllTickets()
        {
            foreach (Ticket t in _tickets)
            {
                if (t != null) t.PrintTicket();
            }
        }

        public void OpenCinema()
        {
            _projector.Start();
        }

        public void CloseCinema()
        {
            _projector.Stop(); 
        }



    }
}
