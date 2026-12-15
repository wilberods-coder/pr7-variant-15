// ПР7, вариант 15, задача 4: заполнить числами от N² до 1 змейкой по столбцам, начиная с правого верхнего угла
//
// шпора по функциям:
// Main - ввод N, заполнение и вывод матрицы
// FillSnake - заполняет N x N числами от N² до 1 змейкой по столбцам из правого верхнего угла
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task4
{
    internal class Program
    {
        static void Main()
        {
            // N - размер квадратной матрицы
            int size = ReadSize("Введите N: ");
            // матрицу заполняет алгоритм, а не пользователь
            int[,] matrix = FillSnake(size);

            Console.WriteLine("Змейка по столбцам из правого верхнего угла:");
            PrintMatrix(matrix);
        }

        static int[,] FillSnake(int size)
        {
            // пустая матрица N x N
            int[,] matrix = new int[size, size];
            // начинаю с N² и уменьшаю
            int value = size * size;

            // столбцы справа налево
            for (int j = size - 1; j >= 0; j--)
            {
                // сколько столбцов уже пройдено: чётное - вниз, нечётное - вверх
                if ((size - 1 - j) % 2 == 0)
                {
                    // сверху вниз
                    for (int i = 0; i < size; i++)
                    {
                        // записываю и сразу уменьшаю на 1
                        matrix[i, j] = value--;
                    }
                }
                else
                {
                    // снизу вверх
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
            // показываю вопрос без перехода на новую строку
            Console.Write(message);
            // сюда TryParse запишет число
            int number;

            // спрашиваю, пока не введут целое число
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                // ввели буквы или пусто - прошу ещё раз
                Console.Write("Нужно целое число: ");
            }

            // число правильное, отдаю его
            return number;
        }

        static int ReadSize(string message)
        {
            // сначала просто читаю число
            int size = ReadNumber(message);

            // размер не может быть нулевым или отрицательным
            while (size <= 0)
            {
                // переспрашиваю, пока не будет больше нуля
                size = ReadNumber("Размер должен быть больше нуля: ");
            }

            return size;
        }

        static void PrintMatrix(int[,] matrix)
        {
            // GetLength(0) - сколько строк
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                // GetLength(1) - сколько столбцов
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // 6 - ширина столбца, чтобы было ровно
                    Console.Write($"{matrix[i, j],6}");
                }

                // строка закончилась - переход на новую
                Console.WriteLine();
            }
        }
    }
}
