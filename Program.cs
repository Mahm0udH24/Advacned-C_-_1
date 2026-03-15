namespace Advacned_C___1
{
    public class Program
    {
        public static void Main()
        {
            var userCache = new Cache<int, string>();

           
            userCache.Add(101, "Alice", TimeSpan.FromSeconds(2));

            Console.WriteLine($"Contains 101: {userCache.Contains(101)}"); 
            Console.WriteLine($"User 101: {userCache.Get(101)}");         

         
            System.Threading.Thread.Sleep(2500);

            Console.WriteLine($"User 101 (after 2.5s): {userCache.Get(101)}"); 
        }
    }
}