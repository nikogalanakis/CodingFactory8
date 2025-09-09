namespace TwoDimArrayApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declare and initialize a 2D array
            int[,] matrix = new int[3, 4]
            {
                { 1, 2, 3, 4 },
                { 5, 6, 7, 8 },
                { 9, 10, 11, 12 }
            };
            int[][] jagged = new int[2][];
            jagged[0] = new int[4] { 1, 2, 3, 4 }; 
            jagged[1]  = new int[5 ] { 2,3,4,5, 6 };
            // Accessing elements in the 2D array   
            

            // Print the elements of the 2D array
            for (int i = 0; i < matrix.GetLength(0); i++) // GetLength(0) returns the number of rows
            {
                for (int j = 0; j < matrix.GetLength(1); j++) // GetLength(1) returns the number of columns
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
