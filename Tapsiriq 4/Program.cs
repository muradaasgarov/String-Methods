void SozleriAyriYaz(string metn)
{
    string[] sozler = metn.Split(' ');

    for (int i = 0; i < sozler.Length; i++)
    {
        Console.WriteLine($"{i + 1}-ci soz: {sozler[i]}");
    }
}

Console.Write("Metni daxil edin: ");
string metn = Console.ReadLine() ?? "";

SozleriAyriYaz(metn);
