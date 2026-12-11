namespace ConvertStringIntoBoolean
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter True or False :");
            string str = Console.ReadLine();
            bool b = bool.Parse(str);
            Console.WriteLine("String Value = " + str);
            Console.WriteLine("Boolean Value = " + b);
            Console.WriteLine("Type = " + b.GetType());
        }
    }
}