namespace task_leapYear
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int year;

            Console.WriteLine("enter the years");
            
            year = Convert.ToInt32(Console.ReadLine());

            if(year %400 ==0 || year %4 ==0 && year %4 != 0)
            {
                Console.WriteLine(year + "leap yers");
            }
            else
            {
                Console.WriteLine(year + "not a leap yers");
            }
        }
    }
}
