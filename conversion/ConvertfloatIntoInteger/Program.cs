namespace ConvertfloatIntoInteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Float:");
            float fnum = float.Parse(Console.ReadLine());
            int num = (int)fnum;
            Console.WriteLine("Float Value = " + fnum);
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}
