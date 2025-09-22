internal class Program
{
    private static void Main(string[] args)
    {
        int x;

        Console.Write("Enter array size: ");
        x = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter " + x + " nos.");

        int[] arr = new int[x];

        for(int i = 0; i < arr.Length; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        Array.Sort(arr);
        Console.WriteLine();

        for(int i = 0; i < arr.Length; ++i)
        {
            Console.WriteLine(arr[i]);
        }


        Console.ReadKey();
    }
}