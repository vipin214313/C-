namespace ConvertStringintoDobule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Number in String");
            string str = Console.ReadLine();
            double num = double.Parse(str);
            Console.WriteLine("After convert = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}