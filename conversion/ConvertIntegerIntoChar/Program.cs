namespace ConvertIntegerIntoChar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Integer : ");
            int num = int.Parse(Console.ReadLine());
            char ch = (char)num;
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("Character Value = " + ch);
            Console.WriteLine("Type = " + ch.GetType());
        }
    }
}
