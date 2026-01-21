using System;

namespace Lab5_ModuleProgramming
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Анализ массивов на положительные столбцы ===");

            double[,] array1 = InitializeArray("первого");
            double[,] array2 = InitializeArray("второго");

            Console.WriteLine("\n--- Анализ первого массива ---");
            ProcessArray(array1, "первого");

            Console.WriteLine("\n--- Анализ второго массива ---");
            ProcessArray(array2, "второго");

            Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static double[,] InitializeArray(string arrayName)
        {
            Console.WriteLine($"\nВведите размеры {arrayName} массива:");
            Console.Write("Количество строк (1-10): ");
            int rows = int.Parse(Console.ReadLine());
            Console.Write("Количество столбцов (1-10): ");
            int cols = int.Parse(Console.ReadLine());

            if (rows < 1 || rows > 10 || cols < 1 || cols > 10)
            {
                throw new ArgumentException("Размер массива должен быть от 1×1 до 10×10");
            }

            double[,] array = new double[rows, cols];

            Console.WriteLine($"Введите элементы {arrayName} массива построчно:");
            for (int i = 0; i < rows; i++)
            {
                Console.Write($"Строка {i + 1}: ");
                string[] values = Console.ReadLine().Split(' ');

                for (int j = 0; j < cols; j++)
                {
                    array[i, j] = double.Parse(values[j]);
                }
            }

            return array;
        }

        static void ProcessArray(double[,] array, string arrayName)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
            bool foundPositiveColumns = false;

            Console.WriteLine($"Массив {arrayName}:");
            PrintArray(array);

            Console.WriteLine("Столбцы, содержащие только положительные элементы:");

            for (int j = 0; j < cols; j++)
            {
                if (CheckColumnPositive(array, j))
                {
                    Console.WriteLine($"Столбец {j + 1} (индекс {j})");
                    foundPositiveColumns = true;
                }
            }

            if (!foundPositiveColumns)
            {
                Console.WriteLine($"В {arrayName} массиве нет столбцов, содержащих только положительные элементы.");
            }
        }

        static bool CheckColumnPositive(double[,] array, int columnIndex)
        {
            int rows = array.GetLength(0);

            for (int i = 0; i < rows; i++)
            {
                if (array[i, columnIndex] <= 0)
                {
                    return false;
                }
            }

            return true;
        }

        static void PrintArray(double[,] array)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{array[i, j],8:F2}");
                }
                Console.WriteLine();
            }
        }
    }
}