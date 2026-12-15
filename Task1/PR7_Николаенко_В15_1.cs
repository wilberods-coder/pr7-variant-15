// ПР7, вариант 15, задача 1: найти последнюю строку, состоящую только из чётных чисел
//
// шпора по функциям:
// Main - ввод матрицы, поиск строки и вывод ответа
// FindLastEvenRow - ищет последнюю строку, где все числа чётные; если нет, возвращает -1
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadMatrix - создаёт матрицу rows x cols и заполняет её с клавиатуры
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task1
{
    internal class Program
    {
        static void Main()
        {
            // размеры вводит пользователь
            int rows = ReadSize("Количество строк: ");
            int cols = ReadSize("Количество столбцов: ");
            // заполняю матрицу с клавиатуры
            int[,] matrix = ReadMatrix(rows, cols, "a");

            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            // получаю индекс нужной строки
            int row = FindLastEvenRow(matrix);

            // -1 значит не нашли
            if (row == -1)
            {
                Console.WriteLine("Строк только из чётных чисел нет.");
                return;
            }

            // номер для человека на 1 больше индекса
            Console.WriteLine($"Последняя строка из чётных чисел: {row + 1} (индекс {row})");
        }

        static int FindLastEvenRow(int[,] matrix)
        {
            // иду снизу вверх, первая подходящая и будет последней
            for (int i = matrix.GetLength(0) - 1; i >= 0; i--)
            {
                // пока считаю, что строка подходит
                bool allEven = true;

                // проверяю каждый элемент строки
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // одно нечётное - строка уже не подходит
                    if (matrix[i, j] % 2 != 0)
                    {
                        allEven = false;
                        // дальше проверять смысла нет
                        break;
                    }
                }

                // все чётные - это ответ
                if (allEven)
                {
                    return i;
                }
            }

            // прошли все строки и не нашли
            return -1;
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

        static int[,] ReadMatrix(int rows, int cols, string name)
        {
            // пустая матрица нужного размера
            int[,] matrix = new int[rows, cols];

            // i - номер строки
            for (int i = 0; i < rows; i++)
            {
                // j - номер столбца
                for (int j = 0; j < cols; j++)
                {
                    // в подсказке показываю, какую ячейку вводят
                    matrix[i, j] = ReadNumber($"{name}[{i}, {j}] = ");
                }
            }

            return matrix;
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
