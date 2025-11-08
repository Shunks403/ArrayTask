namespace ArrayTask;

internal static class Task5
{
    public static void Run()
    {
        Console.WriteLine("=== Завдання 5: Об’єднати відсортований масив ===");

        Console.WriteLine("Введіть елементи nums1 (включно з нулями в кінці):");
        int[] nums1 = Array.ConvertAll(Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);

        Console.Write("Введіть m (кількість дійсних елементів у nums1): ");
        int m = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть елементи nums2:");
        int[] nums2 = Array.ConvertAll(Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);

        Console.Write("Введіть n (кількість елементів у nums2): ");
        int n = int.Parse(Console.ReadLine());

        Merge(nums1, m, nums2, n);

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", nums1));
    }

    
    public static void Merge(int[] nums1, int m, int[] nums2, int n)
    {
        int i = m - 1;      
        int j = n - 1;       
        int k = m + n - 1;   

        
        while (j >= 0)
        {
            if (i >= 0 && nums1[i] > nums2[j])
            {
                nums1[k] = nums1[i];
                i--;
            }
            else
            {
                nums1[k] = nums2[j];
                j--;
            }
            k--;
        }
    }
}