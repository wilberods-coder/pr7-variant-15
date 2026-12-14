using System;

namespace Task4
{
    internal class Program
    {
        static void Main()
        {
            int size = ReadSize("Введите N: ");
            int[,] matrix = FillSnake(size);

            Console.WriteLine("Змейка по столбцам из правого верхнего угла:");
            PrintMatrix(matrix);
        }

        static int[,] FillSnake(int size)
        {
            int[,] matrix = new int[size, size];
            // начинаю с N² и уменьшаю
            int value = size * size;

            // столбцы справа налево
            for (int j = size - 1; j >= 0; j--)
            {
                // сколько столбцов уже пройдено: чётное - вниз, нечётное - вверх
                if ((size - 1 - j) % 2 == 0)
                {
                    for (int i = 0; i < size; i++)
                    {
                        matrix[i, j] = value--;
                    }
                }
                else
                {
                    for (int i = size - 1; i >= 0; i--)
                    {
                        matrix[i, j] = value--;
                    }
                }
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
