namespace ConvertCharIntoInteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Character :");
            char ch = char.Parse(Console.ReadLine());
            int num = (int)ch;
            Console.WriteLine("Character Value = " + ch);
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}
