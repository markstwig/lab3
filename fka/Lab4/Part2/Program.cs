using System.Diagnostics;

int[] array = GenerateArray(10000);
BubbleSort(array);
// PrintArray(array);
Console.Write("Введите значание target: ");
int target = int.Parse(Console.ReadLine());
Console.WriteLine("ЛИНЕЙНЫЙ ПОИСК");
Stopwatch watch = Stopwatch.StartNew();
(int linearResult, int linearIterations) = LinearSearch(array, target);
watch.Stop();
if (linearResult != -1)
{
    Console.WriteLine("Индекс одного из вхождений target: " + linearResult);
} else
{
    Console.WriteLine("В массиве нет вхождений target");
}
Console.WriteLine("Затраченное время: " + watch.Elapsed.TotalMilliseconds);
Console.WriteLine("Количество итераций: " + linearIterations);

Console.WriteLine("БИНАРНЫЙ ПОИСК");
watch.Restart();
(int binaryResult, int binaryIterations) = BinarySearch(array, target);
watch.Stop();
if (binaryResult != -1)
{
    Console.WriteLine("Индекс одного из вхождений target: " + binaryResult);
}
else
{
    Console.WriteLine("В массиве нет вхождений target");
}
Console.WriteLine("Затраченное время: " + watch.Elapsed.TotalMilliseconds);
Console.WriteLine("Количество итераций: " + binaryIterations);
int[] GenerateArray(int n)
{
    int[] array = new int[n];
    Random rd = new Random();
    for (int i = 0; i < n; i++)
    {
        array[i] = rd.Next(1, 10000);
    }
    return array;
}

void BubbleSort(int[] arr)
{
    int n = arr.Length;
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - i - 1; j++)
        {
            if (arr[j] > arr[j + 1])
            {
                int temp = arr[j];
                arr[j] = arr[j + 1];
                arr[j + 1] = temp;
            }
        }
    }
}

(int, int) LinearSearch(int[] array, int target)
{
    int iterations = 0;
    for (int i = 0; i < array.Length; i++)
    {
        iterations++;
        if (array[i] == target)
            return (i, iterations); 
    }
    return (-1, iterations);
}

(int, int) BinarySearch(int[] array, int target)
{
    int left = 0;
    int right = array.Length - 1;
    int iterations = 0;
    while (left <= right)
    {
        iterations++;
        int mid = left + (right - left) / 2;

        if (array[mid] == target)
            return (mid, iterations); 

        if (array[mid] < target)
            left = mid + 1; 
        else
            right = mid - 1; 
    }
    return (-1, iterations); 
}
void PrintArray(int[] array)
{
    foreach (int c in array)
    {
        Console.Write(c + " ");
    }
    Console.WriteLine();
}