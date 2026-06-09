#region PART 01:
/*
 *Q1 : What is the difference between static binding and dynamic binding? When does each one happen? 
 *A1: Static binding happens at compile time, while dynamic binding is used at runtime
 *
 *Q2: What is the difference between method overloading and method overriding?
 *A2: Method overloading is using the same implementation with different parameters or a different number of parameters, Method Overriding means using the same method name but replacing the whole implementation inherited from the parent class.
 *
 *Q3: What keywords are used for Method Overriding? What does each one mean ? 
 *A3: "virtual" is used for the method about to be overridden in parent class, while for the overriding method in the child class the keyword "override" is used 
 *
 */

#endregion

#region PART 02:

using ClassLibrary1;

Cinema cinema1 = new Cinema("Cinema1");

cinema1.OpenCinema();

var ticket1 = new StandardTicket("Inception", 120, "A-1");
var ticket2 = new VIPTicket("Yu-Gi-Oh", 150, true);
var ticket3 = new IMAXTicket("Avatar", 210, true);

//Setting price

ticket1.SetPrice(125);

ticket1.SetPrice(120, 1.1m);

cinema1.AddTicket(ticket1);
cinema1.AddTicket(ticket2);
cinema1.AddTicket(ticket3);

Console.WriteLine("=========Printing Tickets==========");
cinema1.PrintAllTickets();

Console.WriteLine("=========Processing Tickets==========");
Ticket.ProcessTicket(ticket1);

cinema1.CloseCinema();

#endregion