using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace OOP03
{
    internal class Ticket
    {
        private static int ticketCounter = 0;
        public int ticketID { get; }
        private string _movieName;
  
        private double _price;
        public string MovieName
        {
            get { return _movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _movieName = value;
            }
        }
        public double Price
        {
            get { return _price; }
            set
            {
                if (value > 0)
                    _price = value;
            }
        }
        public Ticket(string movieName, double price)
        {
            ticketCounter++;
            ticketID = ticketCounter;
            _movieName = movieName;
            _price = price;
        }
        public double PriceAfterTax
        {
            get
            {
                return _price + (_price * 0.14);
            }
        }
        public static int GetTotalTicketsSold()
        { return ticketCounter; }

        public override string ToString()
        {
            return $"Ticket #{ticketID} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F1} EGP";
        }
    }
    }
