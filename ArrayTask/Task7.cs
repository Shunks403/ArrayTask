namespace ArrayTask;

internal static class Task7
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 7: Перевірити, чи існують N і його подвійник ===");
        Console.WriteLine("Введіть елементи масиву через пробіл:");

        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(parts, int.Parse);

        bool result = CheckIfExist(arr);

        Console.WriteLine($"Результат: {result}");
    }

   
    public static bool CheckIfExist(int[] arr)
    {
        HashSet<int> seen = new HashSet<int>();

        foreach (int num in arr)
        {
            
            if (seen.Contains(num * 2) || (num % 2 == 0 && seen.Contains(num / 2)))
            {
                return true;
            }

            seen.Add(num);
        }

        return false;
    }
}