namespace task_vowel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int ch;

            Console.WriteLine("Enter the characters");
            ch = Convert.ToChar(Console.ReadLine());

            if(ch =='a' || ch=='e' ||ch=='i' || ch=='o' || ch=='u' || ch=='A' || ch=='E' || ch=='I' || ch=='O' || ch == 'U')
            {
                Console.WriteLine("the charcters is constant");
            }
            else
            {
                Console.WriteLine("the charter is note vowel");
            }
        }
    }
}
