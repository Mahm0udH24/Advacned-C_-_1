using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{

    // Q11
    /*
     The Base Class Constraint (where T : BaseClassName) ensures that the type parameter $T$ must either be the specified base class or inherit from it. 
     This allows you to write generic code that can work with a family of related types, as long as they share a common base class.
     By using this constraint, you can access the members of the base class within your generic class or method, knowing that any type used will have those members available.
     */

    public abstract class Ticket
    {
        public string MovieTitle { get; set; } = "Unknown Movie";
        public abstract void PrintDetails();
    }

   
    public class TicketPrinter<T> where T : Ticket
    {
        public void Print(T ticket)
        {
       
            Console.WriteLine($"Processing Ticket for: {ticket.MovieTitle}");

        
            ticket.PrintDetails();
        }
    }

 
    public class StandardTicket : Ticket
    {
        public override void PrintDetails() => Console.WriteLine("Type: Standard | Seat: Normal");
    }

    public class VIPTicket : Ticket
    {
        public override void PrintDetails() => Console.WriteLine("Type: VIP | Seat: Luxury Lounge");
    }
}
