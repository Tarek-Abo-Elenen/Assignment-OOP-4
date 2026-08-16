using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_3
{

    internal class Cinema
    {
        private Ticket[] Tickets = new Ticket[20];

        public static int TicketCount = 0;
        public string CinemaName { get; set; }
        Projector Projector = new Projector();


        public bool AddTicket(Ticket ticket)
        {
            if (TicketCount < Tickets.Length)
            {
                Tickets[TicketCount] = ticket;
                TicketCount++;
                return true;
            }
            return false;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n============ All Tickets ============");
            for (int i = 0; i < TicketCount; i++)
                Tickets[i].PrintTicket();
        }

        public static void ProcessTicket(Ticket ticket)
        {
            Console.WriteLine("\n============ Process Single Ticket ============");
            ticket.PrintTicket();
        }

        public void OpenCinema()
        {
            Console.WriteLine("\n=============== Cinema Opened ===============");
            Projector.Start();
        }
        public void CloseCinema()
        {
            Console.WriteLine("=============== Cinema Closed ===============");
            Projector.Stop();
        }
    }
    internal class Projector
    {
        public bool IsRunning { get; private set; }

        public void Start()
        {
            IsRunning = true;
            Console.WriteLine("Projector Started.");
        }

        public void Stop()
        {
            IsRunning = false;
            Console.WriteLine("Projector Stoped.");
        }
    }
}
