namespace _04Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num, num1, result;
            Console.Write("Enter the Numbers :  ");
            num = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the Numbers : ");
            num1 = Convert.ToInt32(Console.ReadLine());
            result = num + num1;
            Console.Write("Addition is = " + result);
            Console.ReadKey();
        }
    }
}
