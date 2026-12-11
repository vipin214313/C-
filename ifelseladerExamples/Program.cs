namespace ifelseladerExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the optained marks");

            int marks = Convert.ToInt32(Console.ReadLine());

            if (marks >= 90)
            {
                Console.WriteLine("Your garde is : A");
            }else if (marks >= 75)
            {
                Console.WriteLine("Your garde is : B");
            }else if (marks >= 60)
            {
                Console.WriteLine("Your garde is : C");
            }
            else
            {
                Console.WriteLine("You are fails");
            }
        }
    }
}
