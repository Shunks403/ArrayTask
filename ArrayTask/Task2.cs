namespace ArrayTask;

internal static class Task2
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 2: Знайти числа з парною кількістю цифр ===");
        Console.WriteLine("Введіть елементи масиву через пробіл:");

        
        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] nums = Array.ConvertAll(parts, int.Parse);

        int result = FindNumbers(nums);

        Console.WriteLine($"Кількість чисел з парною кількістю цифр: {result}");
    }

    
    public static int FindNumbers(int[] nums)
    {
        int count = 0;

        foreach (int num in nums)
        {
            int digits = CountDigits(num);
            if (digits % 2 == 0)
            {
                count++;
            }
        }

        return count;
    }

    
    private static int CountDigits(int n)
    {
        int digits = 0;
        while (n > 0)
        {
            n /= 10;
            digits++;
        }
        return digits;
    }
}