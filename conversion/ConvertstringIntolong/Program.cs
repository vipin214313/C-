namespace ConvertstringIntolong
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in String");
            string str = Console.ReadLine();
            long num = long.Parse(str);
            Console.WriteLine("String Value = " + str);
            Console.WriteLine("Long Value = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}
