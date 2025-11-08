namespace ArrayTask;

internal static class Task6
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 6: Видалити дублікати з відсортованого масиву ===");
        Console.WriteLine("Введіть елементи відсортованого масиву через пробіл:");

        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] nums = Array.ConvertAll(parts, int.Parse);

        int k = RemoveDuplicates(nums);

        Console.WriteLine($"Кількість унікальних елементів: {k}");
        Console.WriteLine("Масив після обробки (перші k елементів — унікальні):");

        
        for (int i = 0; i < k; i++)
        {
            Console.Write(nums[i] + " ");
        }
        Console.WriteLine();
    }

   
    public static int RemoveDuplicates(int[] nums)
    {
        if (nums.Length == 0) return 0;

        int k = 1; 

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] != nums[k - 1])
            {
                nums[k] = nums[i];
                k++;
            }
        }

        return k;
    }
}