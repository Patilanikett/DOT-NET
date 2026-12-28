
using System;

class Program
{
    static void Main()
    {
        int num = 2, count = 0;

        while (count < 25)
        {
            bool prime = true;
            int i = 2;

            while (i <= Math.Sqrt(num))
            {
                if (num % i == 0)
                {
                    prime = false;
                    break;
                }
                i++;
            }

            if (prime)
            {
                Console.Write(num + " ");
                count++;
            }

            num++;
        }
    }
}
