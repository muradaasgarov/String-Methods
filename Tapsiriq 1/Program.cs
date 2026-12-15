int[] MusbeteCevir(ref int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] < 0)
            arr[i] = -arr[i];
    }
    return arr;
}

Console.Write("Array-in uzunluğu: ");
int[] ededler = new int[Convert.ToInt32(Console.ReadLine())];

for (int i = 0; i < ededler.Length; i++)
{
    Console.Write($"{i + 1}-ci eded: ");
    ededler[i] = Convert.ToInt32(Console.ReadLine());
}

int[] netice = MusbeteCevir(ref ededler);
Console.WriteLine(string.Join(", ", netice));
