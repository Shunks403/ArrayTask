namespace ArrayTask;

internal static class Task1
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 1: Максимальна кількість послідовних 1 у бінарному масиві ===");
        Console.WriteLine("Введіть елементи масиву через пробіл (0 або 1):");

        
        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] nums = Array.ConvertAll(parts, int.Parse);

        
        int result = FindMaxConsecutiveOnes(nums);

        Console.WriteLine($"Максимальна кількість повторень 1: {result}");
    }

   
    public static int FindMaxConsecutiveOnes(int[] nums)
    {
        int maxCount = 0;
        int currentCount = 0;

        foreach (int num in nums)
        {
            if (num == 1)
            {
                currentCount++;
                if (currentCount > maxCount)
                    maxCount = currentCount;
            }
            else
            {
                currentCount = 0;
            }
        }

        return maxCount;
    }
}