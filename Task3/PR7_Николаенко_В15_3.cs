// ПР7, вариант 15, задача 3: в каждом столбце поменять местами минимальный и максимальный элементы
//
// шпора по функциям:
// Main - ввод матрицы, обмен и вывод до/после
// SwapMinAndMaxInColumns - в каждом столбце меняет местами минимальный и максимальный элемент
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadMatrix - создаёт матрицу rows x cols и заполняет её с клавиатуры
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task3
{
    internal class Program
    {
        static void Main()
        {
            // матрица может быть прямоугольной
            int rows = ReadSize("Количество строк: ");
            int cols = ReadSize("Количество столбцов: ");
            int[,] matrix = ReadMatrix(rows, cols, "a");

            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            // меняю прямо в этой матрице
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
                // сначала считаю, что и минимум, и максимум в первой строке
                int minRow = 0;
                int maxRow = 0;

                // с 1, потому что строку 0 уже взял
                for (int i = 1; i < matrix.GetLength(0); i++)
                {
                    // нашёл меньше - запоминаю строку
                    // если одинаковых несколько, берётся первый
                    if (matrix[i, j] < matrix[minRow, j])
                    {
                        minRow = i;
                    }

                    // нашёл больше - запоминаю строку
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
