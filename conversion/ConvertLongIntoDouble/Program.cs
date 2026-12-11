namespace ConvertLongIntoDouble
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in long");
            long num = long.Parse(Console.ReadLine());
            double dnum = (double)num;
            Console.WriteLine("Long Value = " + num);
            Console.WriteLine("Double Value = " + dnum);
            Console.WriteLine("Type = " + dnum.GetType());

        }
    }
}
