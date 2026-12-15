// ПР7, вариант 15, задача 2: каждый элемент главной диагонали заменить суммой элементов его строки
//
// шпора по функциям:
// Main - ввод квадратной матрицы, замена диагонали и вывод до/после
// ReplaceDiagonalWithSums - заменяет каждый matrix[i, i] на сумму i-й строки
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadMatrix - создаёт матрицу rows x cols и заполняет её с клавиатуры
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task2
{
    internal class Program
    {
        static void Main()
        {
            // матрица квадратная, поэтому размер один
            int size = ReadSize("Размер квадратной матрицы: ");
            // строк и столбцов одинаково
            int[,] matrix = ReadMatrix(size, size, "a");

            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            // меняю диагональ прямо в этой матрице
            ReplaceDiagonalWithSums(matrix);

            Console.WriteLine("После замены главной диагонали:");
            PrintMatrix(matrix);
        }

        static void ReplaceDiagonalWithSums(int[,] matrix)
        {
            // одна строка - один элемент диагонали
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                // для каждой строки сумма заново
                int sum = 0;

                // складываю всю строку
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    sum += matrix[i, j];
                }

                // на главной диагонали номер строки = номеру столбца
                // меняю после цикла, чтобы старый элемент тоже вошёл в сумму
                matrix[i, i] = sum;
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
