namespace task_threeNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, c;

            Console.WriteLine("enter the first numbers");
            a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the second numbers");
            b = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the third numbers");
            c = int.Parse(Console.ReadLine());

            if (a <= b && b <= c)
            {
                Console.WriteLine("the smallest numbers is : " + a);
            }
            else if (b <= c && c <= a)
            {
                Console.WriteLine("the smallest numbers is :" + b);
            }
            else
            {
                Console.WriteLine("the smallest numbers is : " + c);
            }
            {

            }
        }
    }
}
