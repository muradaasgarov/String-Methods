Console.OutputEncoding = System.Text.Encoding.UTF8;

string TekrarlariSil(string s)
{
    HashSet<char> gorulen = new HashSet<char>();
    string netice = "";
    foreach (char ch in s)
    {
        if (!gorulen.Contains(ch))
        {
            gorulen.Add(ch);
            netice += ch;
        }
    }
    return netice;
}

Console.Write("String daxil edin: ");
string metn = Console.ReadLine() ?? "";
Console.WriteLine("Netice: " + TekrarlariSil(metn));
