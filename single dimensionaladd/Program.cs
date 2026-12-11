namespace single_dimensionaladd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = new int[4];

            int add = 0;
            Console.WriteLine("enter the four numbers : ");

            for(int x = 0; x < 4; x++)
            {
                arr1[x] = Convert.ToInt32(Console.ReadLine());
                add = add + arr1[x];

            }
            Console.WriteLine("Addition is = " + add);
           
        }
    }
}
