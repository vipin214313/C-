namespace ConvertIntegerIntoString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Integer:");
            int num = int.Parse(Console.ReadLine());
            string str = num.ToString();
            Console.WriteLine("Integer value = " + num);
            Console.WriteLine("String Value = " + str);
            Console.WriteLine("Type = " + str.GetType());
        }
    }
}
