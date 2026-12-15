string DomainQaytar(string email)
{
    int index = email.IndexOf('@');
    string domain = email.Substring(index + 1);
    return domain;
}

Console.Write("Email daxil edin: ");
string email = Console.ReadLine();

string netice = DomainQaytar(email);

Console.WriteLine("Domain: " + netice);
