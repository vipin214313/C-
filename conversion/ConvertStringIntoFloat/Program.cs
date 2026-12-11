namespace ConvertStringIntoFloat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number in String");
            string str = Console.ReadLine();
            float num = float.Parse(str);
            Console.WriteLine("After Convert = " + num);
            Console.WriteLine("Type = " + num.GetType());
        }
    }
}
