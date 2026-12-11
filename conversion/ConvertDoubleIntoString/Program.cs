namespace ConvertDoubleIntoString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Double :");
            double dnum = double.Parse(Console.ReadLine());
            string str = dnum.ToString();
            Console.WriteLine("Double Value = " + dnum);
            Console.WriteLine("String Value = " + str);
            Console.WriteLine("Type = " + str.GetType());
        }
    }
}
