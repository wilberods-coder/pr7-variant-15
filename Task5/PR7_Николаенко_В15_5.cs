using System;

namespace Task5
{
    internal class Program
    {
        static void Main()
        {
            int size = ReadSize("Введите N: ");
            int[,] matrix = FillSpiral(size);

            Console.WriteLine("Спираль из правого нижнего угла по часовой стрелке:");
            PrintMatrix(matrix);
        }

        static int[,] FillSpiral(int size)
        {
            int[,] matrix = new int[size, size];
            int value = size * size;

            // границы ещё не заполненной части
            int top = 0;
            int bottom = size - 1;
            int left = 0;
            int right = size - 1;

            // один проход цикла - одно кольцо спирали
            while (top <= bottom && left <= right)
            {
                // нижняя строка справа налево
                for (int j = right; j >= left; j--)
                {
                    matrix[bottom, j] = value--;
                }
                // строка готова, поднимаю нижнюю границу
                bottom--;

                // левый столбец снизу вверх
                for (int i = bottom; i >= top; i--)
                {
                    matrix[i, left] = value--;
                }
                left++;

                // верхняя строка слева направо
                for (int j = left; j <= right; j++)
                {
                    matrix[top, j] = value--;
                }
                top++;

                // правый столбец сверху вниз
                for (int i = top; i <= bottom; i++)
                {
                    matrix[i, right] = value--;
                }
                right--;
            }

            return matrix;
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
