string[] AdlariQaytar(string[] fullnames)
{
    string[] adlar = new string[fullnames.Length];

    for (int i = 0; i < fullnames.Length; i++)
    {
        int index = fullnames[i].IndexOf(' ');
        adlar[i] = fullnames[i].Substring(0, index);
    }

    return adlar;
}

Console.Write("Nece nefer daxil edeceksiniz: ");
int say = Convert.ToInt32(Console.ReadLine());

string[] fullnames = new string[say];

for (int i = 0; i < say; i++)
{
    Console.Write($"{i + 1}-ci ad soyad: ");
    fullnames[i] = Console.ReadLine();
}

string[] adlar = AdlariQaytar(fullnames);

Console.WriteLine("Adlar:");
for (int i = 0; i < adlar.Length; i++)
{
    Console.WriteLine(adlar[i]);
}
