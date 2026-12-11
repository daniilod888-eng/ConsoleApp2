using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Завдання 1
        int[] arr1 = { 1, 2, 2, 3, 4, 5, 5, 6, 7, 8 };
        int evenCount = 0;
        int oddCount = 0;
        int uniqueCount = 0;

        for (int i = 0; i < arr1.Length; i++)
        {
            if (arr1[i] % 2 == 0)
                evenCount++;
            else
                oddCount++;

            int countSame = 0;
            for (int j = 0; j < arr1.Length; j++)
            {
                if (arr1[i] == arr1[j])
                    countSame++;
            }
            if (countSame == 1)
                uniqueCount++;
        }

        Console.WriteLine("Завдання 1");
        Console.WriteLine("Парних: " + evenCount);
        Console.WriteLine("Непарних: " + oddCount);
        Console.WriteLine("Унікальних: " + uniqueCount);
        Console.WriteLine();

        // Завдання 2
        int[] arr2 = { 12, 4, 7, 1, 9, 6, 15, 3 };
        Console.WriteLine("Завдання 2");
        Console.Write("Введіть порогове значення: ");
        int limit = Convert.ToInt32(Console.ReadLine());
        int lessCount = 0;

        for (int i = 0; i < arr2.Length; i++)
        {
            if (arr2[i] < limit)
                lessCount++;
        }

        Console.WriteLine("Кількість елементів менших за " + limit + ": " + lessCount);
        Console.WriteLine();

        // Завдання 3
        int[] arr3 = { 7, 6, 5, 3, 4, 7, 6, 5, 8, 7, 6, 5 };
        Console.WriteLine("Завдання 3");
        Console.Write("Введіть 1-ше число: ");
        int n1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введіть 2-ге число: ");
        int n2 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введіть 3-тє число: ");
        int n3 = Convert.ToInt32(Console.ReadLine());

        int seqCount = 0;
        for (int i = 0; i <= arr3.Length - 3; i++)
        {
            if (arr3[i] == n1 && arr3[i + 1] == n2 && arr3[i + 2] == n3)
                seqCount++;
        }

        Console.WriteLine("Кількість повторень послідовності: " + seqCount);
        Console.WriteLine();

        // Завдання 4
        int[] a4 = { 1, 2, 3, 4, 2, 6, 8 };
        int[] b4 = { 2, 4, 4, 6, 10, 2 };
        int[] common4 = new int[Math.Min(a4.Length, b4.Length)];
        int commonSize = 0;

        for (int i = 0; i < a4.Length; i++)
        {
            bool inSecond = false;
            for (int j = 0; j < b4.Length; j++)
            {
                if (a4[i] == b4[j])
                {
                    inSecond = true;
                    break;
                }
            }

            if (inSecond)
            {
                bool alreadyAdded = false;
                for (int k = 0; k < commonSize; k++)
                {
                    if (common4[k] == a4[i])
                    {
                        alreadyAdded = true;
                        break;
                    }
                }

                if (!alreadyAdded)
                {
                    common4[commonSize] = a4[i];
                    commonSize++;
                }
            }
        }

        Console.WriteLine("Завдання 4");
        Console.Write("Спільні елементи без повторень: ");
        for (int i = 0; i < commonSize; i++)
        {
            Console.Write(common4[i]);
            if (i < commonSize - 1) Console.Write(" ");
        }
        Console.WriteLine("\n");

        // Завдання 5
        int[,] matrix5 =
        {
            { 14, -3, 25 },
            { 8, 42, 0 },
            { -10, 19, 5 }
        };

        int min5 = matrix5[0, 0];
        int max5 = matrix5[0, 0];

        for (int i = 0; i < matrix5.GetLength(0); i++)
        {
            for (int j = 0; j < matrix5.GetLength(1); j++)
            {
                if (matrix5[i, j] < min5) min5 = matrix5[i, j];
                if (matrix5[i, j] > max5) max5 = matrix5[i, j];
            }
        }

        Console.WriteLine("Завдання 5");
        Console.WriteLine("Мінімум: " + min5);
        Console.WriteLine("Максимум: " + max5);
        Console.WriteLine();

        // Завдання 6
        Console.WriteLine("Завдання 6");
        Console.Write("Введіть речення: ");
        string text6 = Console.ReadLine() ?? "";
        string[] words6 = text6.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine("Кількість слів: " + words6.Length);
        Console.WriteLine();

        // Завдання 7
        Console.WriteLine("Завдання 7");
        Console.Write("Введіть речення: ");
        string text7 = Console.ReadLine() ?? "";
        string[] words7 = text7.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < words7.Length; i++)
        {
            char[] chars = words7[i].ToCharArray();
            Array.Reverse(chars);
            Console.Write(new string(chars));
            if (i < words7.Length - 1) Console.Write(" ");
        }
        Console.WriteLine("\n");

        // Завдання 8
        Console.WriteLine("Завдання 8");
        Console.Write("Введіть речення: ");
        string text8 = (Console.ReadLine() ?? "").ToLower();
        string vowels = "аеєиіїоуюяaeiouy";
        int vowelCount = 0;

        for (int i = 0; i < text8.Length; i++)
        {
            if (vowels.IndexOf(text8[i]) != -1)
                vowelCount++;
        }

        Console.WriteLine("Кількість голосних літер: " + vowelCount);
        Console.WriteLine();

        // Завдання 9
        Console.WriteLine("Завдання 9");
        Console.Write("Введіть вихідний рядок: ");
        string source9 = Console.ReadLine() ?? "";
        Console.Write("Введіть підрядок для пошуку: ");
        string sub9 = Console.ReadLine() ?? "";

        int subCount = 0;
        if (sub9.Length > 0)
        {
            int index = source9.IndexOf(sub9, 0);
            while (index != -1)
            {
                subCount++;
                index = source9.IndexOf(sub9, index + sub9.Length);
            }
        }

        Console.WriteLine("Результат пошуку: " + subCount);
        Console.WriteLine();

        // Завдання 10
        Console.WriteLine("Завдання 10");
        string str10;
        if (args.Length > 0)
        {
            str10 = args[0];
        }
        else
        {
            Console.Write("Введіть рядок для перестановок: ");
            str10 = Console.ReadLine() ?? "";
        }

        if (str10.Length > 0)
        {
            Permute(str10.ToCharArray(), 0);
        }
        Console.WriteLine();

        // Завдання 11
        Console.WriteLine("Завдання 11");
        string str11;
        if (args.Length > 1)
        {
            str11 = args[1];
        }
        else if (args.Length == 1)
        {
            str11 = args[0];
        }
        else
        {
            Console.Write("Введіть текст для частотного аналізу: ");
            str11 = Console.ReadLine() ?? "";
        }

        char[] seen = new char[str11.Length];
        int seenCount = 0;

        for (int i = 0; i < str11.Length; i++)
        {
            char ch = str11[i];
            bool alreadyPrinted = false;
            for (int k = 0; k < seenCount; k++)
            {
                if (seen[k] == ch)
                {
                    alreadyPrinted = true;
                    break;
                }
            }

            if (!alreadyPrinted)
            {
                int freq = 0;
                for (int j = 0; j < str11.Length; j++)
                {
                    if (str11[j] == ch)
                        freq++;
                }

                seen[seenCount] = ch;
                seenCount++;
                Console.WriteLine(ch + ": " + freq);
            }
        }
    }

    static void Permute(char[] chars, int index)
    {
        if (index == chars.Length - 1)
        {
            Console.WriteLine(new string(chars));
            return;
        }

        for (int i = index; i < chars.Length; i++)
        {
            char temp = chars[index];
            chars[index] = chars[i];
            chars[i] = temp;

            Permute(chars, index + 1);

            temp = chars[index];
            chars[index] = chars[i];
            chars[i] = temp;
        }
    }
}