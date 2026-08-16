using Assignment_OOP_3;

Cinema cinema = new Cinema();
cinema.OpenCinema();

Console.WriteLine("\n============ SetPrice Test ============");
Ticket basic = new Ticket("darkside",100);
basic.SetPrice(150);
basic.SetPrice(100,1.5);

StandardTicket standard = new StandardTicket("Inception", 100, "G14");
VIPTicket vip = new VIPTicket("The Godfather", 250, true);
IMAXTicket imax = new IMAXTicket("Dune: Part Two", 200, true);

cinema.AddTicket(standard);
cinema.AddTicket(vip);
cinema.AddTicket(imax);

cinema.PrintAllTickets();

Cinema.ProcessTicket(vip);

cinema.CloseCinema();