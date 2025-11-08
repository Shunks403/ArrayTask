namespace ArrayTask;

internal static class Task9
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 9: Замінити елементи на найбільший елемент праворуч ===");
        Console.WriteLine("Введіть елементи масиву через пробіл:");

        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(parts, int.Parse);

        int[] result = ReplaceElements(arr);

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", result));
    }

    
    public static int[] ReplaceElements(int[] arr)
    {
        int n = arr.Length;
        int maxRight = -1; 

        
        for (int i = n - 1; i >= 0; i--)
        {
            int current = arr[i];
            arr[i] = maxRight;  
            if (current > maxRight)
            {
                maxRight = current; 
            }
        }

        return arr;
    }
}