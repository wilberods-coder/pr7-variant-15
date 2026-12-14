using System;

namespace Task2
{
    internal class Program
    {
        static void Main()
        {
            // матрица квадратная, поэтому размер один
            int size = ReadSize("Размер квадратной матрицы: ");
            int[,] matrix = ReadMatrix(size, size, "a");

            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            ReplaceDiagonalWithSums(matrix);

            Console.WriteLine("После замены главной диагонали:");
            PrintMatrix(matrix);
        }

        static void ReplaceDiagonalWithSums(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                // для каждой строки сумма заново
                int sum = 0;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    sum += matrix[i, j];
                }

                // меняю после цикла, чтобы старый элемент тоже вошёл в сумму
                matrix[i, i] = sum;
            }
        }

        static int ReadNumber(string message)
        {
            Console.Write(message);
            int number;

            // спрашиваю, пока не введут целое число
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Нужно целое число: ");
            }

            return number;
        }

        static int ReadSize(string message)
        {
            int size = ReadNumber(message);

            // размер не может быть нулевым или отрицательным
            while (size <= 0)
            {
                size = ReadNumber("Размер должен быть больше нуля: ");
            }

            return size;
        }

        static int[,] ReadMatrix(int rows, int cols, string name)
        {
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = ReadNumber($"{name}[{i}, {j}] = ");
                }
            }

            return matrix;
        }

        static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // 6 - ширина столбца, чтобы было ровно
                    Console.Write($"{matrix[i, j],6}");
                }

                Console.WriteLine();
            }
        }
    }
}
