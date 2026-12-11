namespace ifElseeveOddExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the numbes");

            int num = Convert.ToInt32(Console.ReadLine());

            if (num % 2 == 0)
            {
                Console.WriteLine("given numbers is even numvers");
            }
            else
            {
                Console.WriteLine("the given numbers id odd");
            }
        }
    }
}
