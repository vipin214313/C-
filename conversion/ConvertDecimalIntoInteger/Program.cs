namespace ConvertDecimalIntoInteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Decimal :");
            decimal dnum = decimal.Parse(Console.ReadLine());
            int num = (int)dnum;
            Console.WriteLine("Decimal Value = " + dnum);
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}