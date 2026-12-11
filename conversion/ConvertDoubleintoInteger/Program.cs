namespace ConvertDoubleintoInteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Dobule :");
            double dnum = double.Parse(Console.ReadLine());
            int num = (int)dnum;
            Console.WriteLine("Double Value = " + dnum);
            Console.WriteLine(" Integer Value = " +num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}
