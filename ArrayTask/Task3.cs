namespace ArrayTask;

internal static class Task3
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 3: Квадрати відсортованого масиву ===");
        Console.WriteLine("Введіть елементи масиву через пробіл (відсортовані за неспаданням):");

        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] nums = Array.ConvertAll(parts, int.Parse);

        int[] result = SortedSquares(nums);

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", result));
    }

    
    public static int[] SortedSquares(int[] nums)
    {
        int n = nums.Length;
        int[] result = new int[n];
        int left = 0;
        int right = n - 1;
        int pos = n - 1;

        
        while (left <= right)
        {
            int leftSquare = nums[left] * nums[left];
            int rightSquare = nums[right] * nums[right];

            if (leftSquare > rightSquare)
            {
                result[pos] = leftSquare;
                left++;
            }
            else
            {
                result[pos] = rightSquare;
                right--;
            }

            pos--;
        }

        return result;
    }
}