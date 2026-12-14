using System;

namespace Task3
{
    internal class Program
    {
        static void Main()
        {
            int rows = ReadSize("Количество строк: ");
            int cols = ReadSize("Количество столбцов: ");
            int[,] matrix = ReadMatrix(rows, cols, "a");

            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            SwapMinAndMaxInColumns(matrix);

            Console.WriteLine("После обмена минимума и максимума в столбцах:");
            PrintMatrix(matrix);
        }

        static void SwapMinAndMaxInColumns(int[,] matrix)
        {
            // иду по столбцам, поэтому внешний цикл по j
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                // запоминаю номера строк, а не сами значения
                int minRow = 0;
                int maxRow = 0;

                for (int i = 1; i < matrix.GetLength(0); i++)
                {
                    // если одинаковых несколько, берётся первый
                    if (matrix[i, j] < matrix[minRow, j])
                    {
                        minRow = i;
                    }

                    if (matrix[i, j] > matrix[maxRow, j])
                    {
                        maxRow = i;
                    }
                }

                // обмен через временную переменную
                int temp = matrix[minRow, j];
                matrix[minRow, j] = matrix[maxRow, j];
                matrix[maxRow, j] = temp;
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
