using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    // Q10

    /*
     The Interface Constraint (where T : IInterfaceName) ensures that the type parameter $T$ must implement a specific interface.

      Inside a generic class or method, the compiler doesn't know what properties or methods $T$ has. By adding an interface constraint, you tell the compiler: "I guarantee that $T$ will have the methods defined in this interface
     */


    public interface INotifiable
    {
        void SendNotification(string message);
    }

 
    public class Messenger<T> where T : INotifiable
    {
        public void Notify(T target, string msg)
        {
     
            target.SendNotification(msg);
        }
    }

    
    public class User1 : INotifiable
    {
        public string Email { get; set; } = "enter your email";
        public void SendNotification(string message) => Console.WriteLine($"Email sent to {Email}: {message}");
    }

    public class SystemAlert : INotifiable
    {
        public void SendNotification(string message) => Console.WriteLine($"System Alert Logged: {message}");
    }

    
}
