namespace SumofDiagonalElements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int r, c, i, j, sum = 0; 
            Console.WriteLine("enter row size,column size values");
            r = int.Parse(Console.ReadLine());
            c = int.Parse(Console.ReadLine());
            int[,] a = new int[r, c];
            Console.WriteLine("enter array elements");
            for (i = 0; i < r; i++)
            {
                for (j = 0; j < c; j++)
                {
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("entered array elements are");
            for (i = 0; i < r; i++)
            {
                for (j = 0; j < c; j++)
                {
                    Console.Write(a[i, j] + " ");//here it is adding the sum of diagonal elements
                    if (i == j)
                    {
                        sum = sum + a[i, j];
                    }
                }
                Console.WriteLine(); // new line at each row
            }
            Console.WriteLine("Sum of Diagonal elements is " + sum);
            Console.ReadLine();

        }
    }
}
