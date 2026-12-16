using KaracsonyiVasar;

List<Arus> arusok = new List<Arus>();

string[] beolvas = File.ReadAllLines("arusok.txt");

Console.WriteLine("Rögzített karácsonyi árusok:");

foreach (string sor in beolvas)
{
    arusok.Add(new Arus(sor));

}
foreach (Arus arus in arusok)
{
    Console.WriteLine(arus);
}

Console.WriteLine();

