using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_3
{
    internal class Ticket
    {
        private double price;
        private static int ticketCounter = 0;
        private string movieName;

        public int TicketId { get; }

        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public double Price
        {
            get => price;
            set
            {
                if (price > 0)
                    price = value;
            }
        }

        public double PriceAfterTax => price * 1.14;


        public Ticket(string MovieName, double price)
        {
            if (price <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Price must be greater than 0.");
            }
            this.MovieName = MovieName;
            this.price = price;
            TicketId = ++ticketCounter;
        }

        public virtual void PrintTicket() => Console.WriteLine(this.ToString());

        public void SetPrice(double price)
        {
            this.price = price;
            Console.WriteLine($"Setting price directly: {this.Price}");
        }
        public void SetPrice(double price, double multiplier)
        {
            this.price = price * multiplier;
            Console.WriteLine($"Setting price with multiplier: {this.Price}");
        }
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public override string  ToString()
        {
           return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP ";
        }
    }

    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, double price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override void PrintTicket() => Console.WriteLine(this.ToString());


        public override string ToString()
        {
            return $"{base.ToString()} | Type: Standard | Seat: {SeatNumber}";
        }

    }

    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public double ServiceFee { get; } = 50;

        public new double PriceAfterTax => (Price + ServiceFee) * 1.14;

        public VIPTicket(string movieName, double price, bool loungeAccess)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override void PrintTicket() => Console.WriteLine(this.ToString());

        public override string ToString()
        {
            return $"{base.ToString()} | Type: VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee} EGP";
        }

    }
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, (double)(is3D ? price + 30 : price))
        {
            Is3D = is3D;
        }
        public override void PrintTicket() => Console.WriteLine(this.ToString());

        public override string ToString()
        {
            return $"{base.ToString()} | Type: IMAX | 3D: {(Is3D ? "Yes" : "No")}";
        }
    }
}
