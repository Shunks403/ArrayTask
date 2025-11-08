namespace ArrayTask;

internal static class Task8
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 8: Дійсний гірський масив ===");
        Console.WriteLine("Введіть елементи масиву через пробіл:");

        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(parts, int.Parse);

        bool result = ValidMountainArray(arr);

        Console.WriteLine($"Результат: {result}");
    }

    
    public static bool ValidMountainArray(int[] arr)
    {
        int n = arr.Length;
        if (n < 3) return false;

        int i = 0;

       
        while (i + 1 < n && arr[i] < arr[i + 1])
        {
            i++;
        }

        
        if (i == 0 || i == n - 1)
        {
            return false;
        }

        
        while (i + 1 < n && arr[i] > arr[i + 1])
        {
            i++;
        }

        
        return i == n - 1;
    }
}