
using System;

class Program
{
    static void Main()
    {
        int num = 2, count = 0;

        do
        {
            bool prime = true;
            int i = 2;

            do
            {
                if (i > Math.Sqrt(num))
                    break;

                if (num % i == 0)
                {
                    prime = false;
                    break;
                }

                i++;
            }
            while (true);

            if (prime)
            {
                Console.Write(num + " ");
                count++;
            }

            num++;
        }
        while (count < 25);
    }
}
