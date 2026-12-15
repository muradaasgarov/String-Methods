bool YalnizHerflerdir(string yazi)
{
    for (int i = 0; i < yazi.Length; i++)
    {
        if (!char.IsLetter(yazi[i]))
        {
            return false;
        }
    }
    return true;
}

Console.Write("Yazini daxil edin: ");
string yazi = Console.ReadLine();

if (YalnizHerflerdir(yazi))
{
    Console.WriteLine("Yazi yalniz herflerden ibaretdir");
}
else
{
    Console.WriteLine("Yazida herfden basqa simvol var");
}
