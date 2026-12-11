namespace forLoopsExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the numbers");
            int num = Convert.ToInt32(Console.ReadLine());
           for (int  i= 1; i <= num; i++)
            {
                Console.WriteLine(i);
            }
        }
    }
}
