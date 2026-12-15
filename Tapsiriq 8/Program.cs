string IlkHerfBoyuk(string yazi)
{
    string ilkHerf = yazi.Substring(0, 1).ToUpper();
    string qalan = yazi.Substring(1).ToLower();
    return ilkHerf + qalan;
}

Console.Write("Yazini daxil edin: ");
string yazi = Console.ReadLine();

string netice = IlkHerfBoyuk(yazi);

Console.WriteLine(netice);
