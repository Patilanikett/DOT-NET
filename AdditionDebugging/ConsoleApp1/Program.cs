namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Array Examples!!!");
            int[] numbers = new int[] { 10, 20, 30, 40 };
            for (int i = 0; i < numbers.Length; i++) 
            {
             Console.WriteLine(numbers[i]);

            }

            Console.WriteLine();
            int[,] values = new int[2, 2] { { 100, 100 }, { 200, 200 } };
            for (int i = 0; i < 2; i++)
            { 
            Console.WriteLine($"Row - {i}");
                for (int j = 0; j < 2; j++) 
                {
                    Console.WriteLine($"Column - {values[i,j]}");
                }

            }

            Console.WriteLine();
            int[][] marks = new int[3][];
            marks[0] = new int[3] { 10, 20, 40 };
            marks[1] = new int[5] { 10, 20, 30, 40, 50 };
            marks[2] = new int[2] { 10, 20, };

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Row -{i} - ");
                for (int j = 0; j < marks[i].Length; j++)

                {
                    Console.WriteLine($"\t{marks[i][j]}");
                
                }
                Console.WriteLine();
            
            }

        }
    }
}
