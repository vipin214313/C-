namespace ConvertStringToInt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Number in String Value:");
            string str = Console.ReadLine();
            int num = int.Parse(str);
            Console.WriteLine("After Convert = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}
