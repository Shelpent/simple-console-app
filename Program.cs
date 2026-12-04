using System;
using System.Diagnostics;

namespace lab3
{
    class Program
    {
        static void Main()
        {
            bool menu = true;
            while (true)
            {
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                System.Console.WriteLine("3. Сортировка массивов");
                System.Console.WriteLine("4. Выход");

                byte result = ControlInput();
                switch (result)
                {
                    case 1:
                        GuessGame();
                        break;
                    case 2:
                        Student();
                        break;
                    case 3:
                        SortArray();
                        break;
                    case 4:
                        Exit();
                        break;
                }
            }
        }
        static byte ControlInput()
        {
            byte result;
            while (byte.TryParse(Console.ReadLine(), out result) == false || result < 1 || result > 4)
            {
                Console.WriteLine("Неверный ввод. Пожалуйста, введите число от 1 до 4.");
            }
            return result;
        }


        static double MathCalculation()
        {
            double PI = Math.PI;
            double E = Math.E;

            Console.WriteLine("Введите число:");
            double a = ControlInput2();
            a = a * PI / 180;
            double v2 = (Math.Sin(a) + Math.Tan(2 * a)) / Math.Sqrt(Math.Log(Math.Pow(E, 2), 3));
            return v2;
        }

        static double ControlInput2()
        {
            double result2;
            while (true)
            {
                var input = Console.ReadLine();
                if (double.TryParse(input, out result2))
                {
                    Console.WriteLine("А теперь угадайте ответ, у вас 3 попытки");
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Пожалуйста, введите число");
                }
            }
            return result2;
        }
        static void GuessGame()
        {
            double v2 = MathCalculation();

            double userAnswer = 0;
            double answer = Math.Round(v2, 2);
            double attempts = 0;

            while (attempts < 3 && userAnswer != answer)
            {
                Console.WriteLine("Введите число");
                if (double.TryParse(Console.ReadLine(), out userAnswer))
                {
                    attempts++;
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Пожалуйста, попробуйте снова");
                }
            }
            Console.WriteLine(userAnswer == answer ? "Вы угадали" : "Вы не угадали");
            Console.WriteLine("Правильный ответ " + answer);
        }


        static void Student()
        {
            Console.WriteLine("Колчаковский Иван Сергеевич. группа 6102-090301D");

        }

        static int EnterArraySize()
        {
            int sizeArr;
            do
            {
                Console.WriteLine("Введите размер массива (от 1 до 10):");

                if (int.TryParse(Console.ReadLine(), out sizeArr) && sizeArr >= 1 && sizeArr <= 1000000000)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Пожалуйста, попробуйте снова.");
                }
            }
            while (true);
            return sizeArr;
        }

        static int[] GenerateRandomArray(int sizeArr)
        {
            Random random = new Random();
            int[] numbers = new int[sizeArr];

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(0, 250);
            }

            if (numbers.Length < 11)
            {
                Console.WriteLine("Сгенерированный массив: " + string.Join(" ", numbers));
            }
            else
            {
                
            }
            return numbers;
        }
        static void SortArray()
        {
            int[] numbers = GenerateRandomArray(EnterArraySize());

            int[] arr1 = BubbleSort((int[])numbers.Clone(), out double time);
            int[] arr2 = ShakerSort((int[])numbers.Clone(), out double time2);
            OutputArray(arr1, arr2, time, time2);
        }
        static void OutputArray(int[] arr1, int[] arr2, double time, double time2)
        {
            if (arr1.Length < 11 || arr2.Length < 11)
            {
                Console.WriteLine("Отсортированный массив баблом: " + string.Join(" ", arr1));
                Console.WriteLine("Отсортированный массив шейкером: " + string.Join(" ", arr2));

                Console.WriteLine($"Время Bubble Sort: {time} мс");
                Console.WriteLine($"Время Shaker Sort: {time2} мс");
            }
            else
            {
                Console.WriteLine($"Время Bubble Sort: {time} мс");
                Console.WriteLine($"Время Shaker Sort: {time2} мс");
            }


        }

        static int[] BubbleSort(int[] arr1, out double time)
        {
            Stopwatch bubble = new Stopwatch();
            bubble.Start();
            for (int i = 0; i < arr1.Length - 1; i++)
            {
                for (int j = 0; j < arr1.Length - 1 - i; j++)
                {
                    if (arr1[j] > arr1[j + 1])
                    {
                        int temp = arr1[j];
                        arr1[j] = arr1[j + 1];
                        arr1[j + 1] = temp;
                    }
                }
            }
            bubble.Stop();
            time = bubble.Elapsed.TotalMilliseconds;
            return arr1;
        }
        static int[] ShakerSort(int[] arr2, out double time2)
        {
            Stopwatch shaker = new Stopwatch();
            shaker.Start();
            int left = 0;
            int right = arr2.Length - 1;

            while (left < right)
            {
                bool swapped = false;
                for (int i = left; i < right; i++)
                {
                    if (arr2[i] > arr2[i + 1])
                    {
                        int temp = arr2[i];
                        arr2[i] = arr2[i + 1];
                        arr2[i + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped)
                {
                    break;
                }

                right--;
                swapped = false;
                for (int i = right; i > left; i--)
                {
                    if (arr2[i - 1] > arr2[i])
                    {
                        int temp = arr2[i - 1];
                        arr2[i - 1] = arr2[i];
                        arr2[i] = temp;
                        swapped = true;
                    }
                }
                if (!swapped)
                {
                    break;
                }

                left++;
            }

            shaker.Stop();
            time2 = shaker.Elapsed.TotalMilliseconds;
            return arr2;
        }
        static void Exit()
        {
            Console.WriteLine("Для выхода нажмите д, а если хотите остаться нажмите н");

            string input = Console.ReadLine();

            bool value = true;

            while (value)
            {
                if (input == "д" || input == "Д")
                {
                    Environment.Exit(0);
                }
                else if (input == "н" || input == "Н")
                {
                    value = false;
                    Console.WriteLine("Вы остались в программе");
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Пожалуйста, попробуйте снова");
                }

                if (value)
                {
                    input = Console.ReadLine();
                }
            }
        }

    }
}
