namespace ArrayTask;

internal static class Task4
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 4: Подвійні нулі ===");
        Console.WriteLine("Введіть елементи масиву через пробіл:");

        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arr = Array.ConvertAll(parts, int.Parse);

        DuplicateZeros(arr);

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", arr));
    }

    
    public static void DuplicateZeros(int[] arr)
    {
        int n = arr.Length;
        int possibleDups = 0;
        int last = n - 1;

        
        for (int left = 0; left <= last - possibleDups; left++)
        {
            if (arr[left] == 0)
            {
                
                if (left == last - possibleDups)
                {
                    arr[last] = 0; 
                    last--;
                    break;
                }
                possibleDups++;
            }
        }

       
        int i = last - possibleDups;
        for (; i >= 0; i--)
        {
            if (arr[i] == 0)
            {
                arr[i + possibleDups] = 0;
                possibleDups--;
                arr[i + possibleDups] = 0;
            }
            else
            {
                arr[i + possibleDups] = arr[i];
            }
        }
    }
}