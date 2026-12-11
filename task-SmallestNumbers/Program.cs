namespace task_gretestTwo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2;
            Console.WriteLine("Enter the first numbers");
            num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the second numbes");
            num2 = int.Parse(Console.ReadLine());

            if (num1 > num2)
            {
                Console.WriteLine("smallest numbers is : " + num2);
            }
            else if (num2 > num1)
            {
                Console.WriteLine("Smallest numbers is : " + num1);
            }
            else
            {
                Console.WriteLine("Both numbers are equeals");
            }
        }
    }
}
