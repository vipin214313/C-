namespace ConvertStringIntoShort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number :");
            string str = Console.ReadLine();
            short num = short.Parse(str);
            Console.WriteLine("String Value = " + str);
            Console.WriteLine("Short Value = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}