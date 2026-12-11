namespace NestedExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int age, weight;
            Console.WriteLine("enetr the you age");
            age = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Enter the your weight");
           
            weight = Int32.Parse(Console.ReadLine());
            if (age >= 18)
            {
                if (weight > 50)
                {
                    Console.WriteLine("you are note eligible for blodd donation");
                }
                else
                {
                    Console.WriteLine("you are not eligible for blood donation");
                }
            }
            else
            {
                Console.WriteLine("you are must be greater than 18");
            }
        }
    }
}
