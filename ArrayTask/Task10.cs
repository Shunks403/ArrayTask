namespace ArrayTask;

internal static class Task10
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 10: Відсортувати масив за парністю ===");
        Console.WriteLine("Введіть елементи масиву через пробіл:");

        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] nums = Array.ConvertAll(parts, int.Parse);

        int[] result = SortArrayByParity(nums);

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", result));
    }

   
    public static int[] SortArrayByParity(int[] nums)
    {
        int left = 0;
        int right = nums.Length - 1;

        
        while (left < right)
        {
           
            if (nums[left] % 2 == 0)
            {
                left++;
            }
            
            else if (nums[right] % 2 == 1)
            {
                right--;
            }
           
            else
            {
                int temp = nums[left];
                nums[left] = nums[right];
                nums[right] = temp;
                left++;
                right--;
            }
        }

        return nums;
    }
}