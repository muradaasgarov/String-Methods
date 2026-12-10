string Repeat(string word, int count = 1)
{
    string netice = "";
    for (int i = 0; i < count; i++)
    {
        netice += word;
    }
    return netice;
}

Console.Write("Söz: ");
string soz = Console.ReadLine();

Console.Write("Say: ");
int say = Convert.ToInt32(Console.ReadLine());

Console.WriteLine(Repeat(soz));      
Console.WriteLine(Repeat(soz, say)); 