using System;

public class Program
{
    static int[] FillFromFile()
    {
        Console.Write("Enter the file's path: ");
        string path = Console.ReadLine();

        string fileText = File.ReadAllText(path);

        string[] nums = fileText.Split(' ');

        int n = nums.Length;
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(nums[i]);
        }

        Console.WriteLine("-----------------------------------------------------------");
        Console.Write("Array from the file: ");
        Console.WriteLine("[" + string.Join(", ", arr) + "]");

        return arr;
    }

    static int[] FillFromKeyboard()
    {
        Console.Write("Enter the size of the array: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Enter {i + 1} element: ");
            arr[i] = int.Parse(Console.ReadLine());
        }


        Console.WriteLine("-----------------------------------------------------------");
        Console.Write("Array filled with your elements: ");
        Console.WriteLine("[" + string.Join(", ", arr) + "]");

        return arr;
    }

    static int[] FillRandom()
    {
        Console.Write("Enter the size of the array: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];

        Random random = new Random();

        for (int i = 0; i < n; i++)
        {
            arr[i] = random.Next(-100, 101);
        }

        Console.WriteLine("-----------------------------------------------------------");
        Console.Write("Randomly filled array: ");
        Console.WriteLine("[" + string.Join(", ", arr) + "]");

        return arr;
    }

    static void FindElements(int[] arr)
    {
        bool hasNegative = false;
        bool hasPositive = false;
        int maxNegative = 0;
        int minPositive = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < 0) {
                if (hasNegative == false)
                {
                    maxNegative = arr[i];
                    hasNegative = true;
                }
                else if (arr[i] > maxNegative) { maxNegative = arr[i]; }
            }

            if (arr[i] > 0)
            {
                if (hasPositive == false)
                {
                    minPositive = arr[i];
                    hasPositive = true;
                }
                else if (arr[i] < minPositive) { minPositive = arr[i]; }
            }
        }

        if (hasNegative) { Console.WriteLine($"Max negative element: {maxNegative}"); }
        else { Console.WriteLine("No negative elements found."); }

        if (hasPositive) { Console.WriteLine($"Min positive element: {minPositive}"); }
        else { Console.WriteLine("No positive elements found."); }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("-----------------------------------------------------------");
        Console.WriteLine("Options to fill the array:");
        Console.WriteLine("-----------------------------------------------------------");
        Console.WriteLine("1. From file");
        Console.WriteLine("2. From keyboard");
        Console.WriteLine("3. Randomly");
        Console.WriteLine("-----------------------------------------------------------");
        Console.Write("Your choice: ");

        int choice = int.Parse(Console.ReadLine());
        int[] arr;

        switch (choice)
        {
            case 1:
                arr = FillFromFile();
                break;
            case 2:
                arr = FillFromKeyboard();
                break;
            case 3:
                arr = FillRandom();
                break;
            default:
                Console.WriteLine("-----------------------------------------------------------");
                Console.WriteLine("Invalid choice.");
                return;
        }

        Console.WriteLine("-----------------------------------------------------------");
        FindElements(arr);
    }
}