namespace ConvertStringIntoIntegerUsingParse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number :");
            string str = Console.ReadLine();
            int num = int.Parse(str);
            Console.WriteLine("String Value = " + str);
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}