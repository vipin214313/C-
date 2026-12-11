
using System;

class Program
{
    static void Main()
    {
        double cp, sp;

        Console.Write("Enter Cost Price: ");
        cp = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Selling Price: ");
        sp = Convert.ToDouble(Console.ReadLine());

        if (sp > cp)
        {
            double profit = sp - cp;
            Console.WriteLine("Profit = " + profit);
        }
        else if (cp > sp)
        {
            double loss = cp - sp;
            Console.WriteLine("Loss = " + loss);
        }
        else
        {
            Console.WriteLine("No Profit No Loss");
        }
    }
}
