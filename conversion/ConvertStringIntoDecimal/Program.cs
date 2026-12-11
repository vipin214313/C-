namespace ConvertStringIntoDecimal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in String");
            string str = Console.ReadLine();
            decimal num = decimal.Parse(str);
            Console.WriteLine("String Value = " + str);
            Console.WriteLine("Decimal Value = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}
