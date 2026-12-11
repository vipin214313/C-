namespace conversion
{
    internal class Program
    {
        static void Main(string[] args)
        {
             Console.Write("enter the firs numbers");
            string a = Console.ReadLine();
            Console.Write("enter the second numbers");
            string b = Console.ReadLine();
            int x = int.Parse(a);
            int y = int.Parse(b);
            Console.Write("substract is : =" + (x - y));
            Console.ReadKey();
        }
    }
}
