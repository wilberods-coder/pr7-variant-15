using System;

namespace Task1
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

            int row = FindLastEvenRow(matrix);

            // -1 значит не нашли
            if (row == -1)
            {
                Console.WriteLine("Строк только из чётных чисел нет.");
                return;
            }

            Console.WriteLine($"Последняя строка из чётных чисел: {row + 1} (индекс {row})");
        }

        static int FindLastEvenRow(int[,] matrix)
        {
            // иду снизу вверх, первая подходящая и будет последней
            for (int i = matrix.GetLength(0) - 1; i >= 0; i--)
            {
                bool allEven = true;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // одно нечётное - строка уже не подходит
                    if (matrix[i, j] % 2 != 0)
                    {
                        allEven = false;
                        break;
                    }
                }

                if (allEven)
                {
                    return i;
                }
            }

            return -1;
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
