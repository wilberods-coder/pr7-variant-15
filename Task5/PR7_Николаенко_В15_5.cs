// ПР7, вариант 15, задача 5: заполнить числами от N² до 1 по спирали из правого нижнего угла по часовой стрелке
//
// шпора по функциям:
// Main - ввод N, заполнение и вывод матрицы
// FillSpiral - заполняет N x N числами от N² до 1 по спирали из правого нижнего угла по часовой стрелке
//   порядок одного витка: низ влево -> левый столбец вверх -> верх вправо -> правый столбец вниз
//   после каждой стороны её граница сдвигается внутрь
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task5
{
    internal class Program
    {
        static void Main()
        {
            // N - размер квадратной матрицы
            int size = ReadSize("Введите N: ");
            // матрицу заполняет алгоритм
            int[,] matrix = FillSpiral(size);

            Console.WriteLine("Спираль из правого нижнего угла по часовой стрелке:");
            PrintMatrix(matrix);
        }

        static int[,] FillSpiral(int size)
        {
            // пустая матрица N x N
            int[,] matrix = new int[size, size];
            // начинаю с N² и уменьшаю
            int value = size * size;

            // границы ещё не заполненной части
            int top = 0;
            int bottom = size - 1;
            int left = 0;
            int right = size - 1;

            // один проход цикла - одно кольцо спирали
            // пока границы не сошлись, есть что заполнять
            while (top <= bottom && left <= right)
            {
                // нижняя строка справа налево
                for (int j = right; j >= left; j--)
                {
                    // записываю и сразу уменьшаю на 1
                    matrix[bottom, j] = value--;
                }
                // строка готова, поднимаю нижнюю границу
                bottom--;

                // левый столбец снизу вверх
                for (int i = bottom; i >= top; i--)
                {
                    matrix[i, left] = value--;
                }
                // столбец готов, левая граница вправо
                left++;

                // верхняя строка слева направо
                for (int j = left; j <= right; j++)
                {
                    matrix[top, j] = value--;
                }
                // строка готова, верхняя граница вниз
                top++;

                // правый столбец сверху вниз
                for (int i = top; i <= bottom; i++)
                {
                    matrix[i, right] = value--;
                }
                // столбец готов, правая граница влево
                right--;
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
