namespace ConvertIntegerIntoFloat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Integer");
            int num = int.Parse(Console.ReadLine());
            float fnum = num;
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("Float Value = " + fnum);
            Console.WriteLine("Type = " + fnum.GetType());
        }
    }
}
