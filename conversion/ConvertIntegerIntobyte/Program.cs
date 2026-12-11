namespace ConvertIntegerIntoByte
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in Integer :");
            int num = int.Parse(Console.ReadLine());
            byte b = (byte)num;
            Console.WriteLine("Integer Value = " + num);
            Console.WriteLine("Byte Value = " + b);
            Console.WriteLine("Type = " + b.GetType());
        }
    }
}