namespace foreachExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arrname = new int[5];
            Console.Write("Enter the Size of array numbers : ");
            for(int i = 0; i < 5; i++)
            {
                arrname[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Array of element : ");
            foreach(int n in arrname)
            {
                Console.WriteLine(n);
            }
        }
    }
}
