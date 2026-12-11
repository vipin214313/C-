namespace ConvertIntintodouble
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Integer:");
            int num = int.Parse(Console.ReadLine());
            double dnum = num;
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("double value = " + dnum);
            Console.WriteLine("Type = " + dnum.GetType());
        }
    }
}
