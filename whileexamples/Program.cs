namespace whileexamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the numbers");
            int num = Convert.ToInt32(Console.ReadLine());

            int i = 1;

            while (i <= num)
            {
                Console.WriteLine(i);
                i++;
            }
        }
    }
}
