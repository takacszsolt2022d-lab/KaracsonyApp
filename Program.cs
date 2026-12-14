using KaracsonyApp;
using System.ComponentModel;
using System.IO;
using System.Net.WebSockets;
using System.Security.Cryptography.X509Certificates;


List<Ajandek> lista = new List<Ajandek>();

foreach (var sor in File.ReadAllLines("ajandekok.txt").Skip(1))
{
    if (string.IsNullOrWhiteSpace(sor))
    {
        continue;
    }
    var adatok = sor.Split('|');
    lista.Add(new Ajandek(adatok[0], adatok[1], adatok[2], adatok[3], int.Parse(adatok[4]), int.Parse(adatok[5]), bool.Parse(adatok[6])));
    
}

Console.WriteLine($"Beolvasott sorok száma: {lista.Count}");

int raktaron = lista.Where(x => x.SulyGramm < 1000).Count();

Console.WriteLine($"Raktáron lévő termékek száma legfeljebb 1000 gramm: {raktaron}");

var kategori = lista.Select(x => x.Kategoria).Distinct();

Console.WriteLine($"Kategóriák: {string.Join(", ", kategori)}");

var topharom = lista.OrderByDescending(x => x.GyartasiKoltsegEur).Take(3);

Console.WriteLine("Top 3 legértékesebb karácsonyi ajándék:");
foreach (var item in topharom){
    Console.WriteLine($"{item.ToString()}");
}

int osszesuly = lista.Sum(x => x.SulyGramm);

Console.WriteLine($"Az összes ajándék súlya: {osszesuly} gramm");

var atlagos = lista.Average(x => x.GyartasiKoltsegEur);
Console.WriteLine($"Az átlagos gyártási költség: {atlagos:F1} EUR");

int legkonyebb = lista.Min(x => x.SulyGramm);
int legnehezebb = lista.Max(x => x.SulyGramm);
Console.WriteLine($"A legkönnyebb ajándék súlya: {legkonyebb} gramm");
Console.WriteLine($"A legnehezebb ajándék súlya: {legnehezebb} gramm");


var legdragabb = lista.MaxBy(x => x.GyartasiKoltsegEur);
Console.WriteLine($"A legdrágább ajándék: {legdragabb.Kod} {legdragabb.AjandekNev} ({legdragabb.GyartasiKoltsegEur} EUR)");

var legkonyeb  = lista.MinBy(x => x.SulyGramm);
Console.WriteLine($"A legkönnyebb ajándék: {legkonyeb.Kod} {legkonyeb.AjandekNev} ({legkonyeb.SulyGramm} gramm)");

var keres = lista.FirstOrDefault(x => x.Kod == "AJ-105");

if (keres != null)
{
    Console.WriteLine($"Keresett ajándék: {keres.AjandekNev} {keres.Kategoria} ({keres.Muhely} gramm)");
}

var elsoBecsomagolatlanElektronika = lista.FirstOrDefault(a => a.Kategoria == "Elektronika" && !a.Becsomagolva);
if (elsoBecsomagolatlanElektronika != null)
{
    Console.WriteLine($"Első becsomagolatlan elektronikai ajándék: {elsoBecsomagolatlanElektronika.Kod} - {elsoBecsomagolatlanElektronika.AjandekNev}");
}


bool sulymeghaladas = lista.Any(a => a.SulyGramm > 2000);
Console.WriteLine($"Van 2000 gramm feletti ajándék: {(sulymeghaladas ? "Igen" : "Nem")}");

bool mindenlegalabb10 = lista.All(a => a.GyartasiKoltsegEur >= 10);
Console.WriteLine($"Minden ajándék költsége legalább 10 EUR: {(mindenlegalabb10 ? "Igen" : "Nem")}");


List<string> muhelyek = lista.Select(a => a.Muhely).ToList();
bool szerepeljegpalota = muhelyek.Contains("Jegpalota-muhely");
Console.WriteLine($"Szerepel a Jegpalota-muhely: {(szerepeljegpalota ? "Szerepel" : "Nem szerepel")}");


Console.WriteLine("6. Műhelyenkénti összesítés:");
var muhelyCsoportok = lista.GroupBy(a => a.Muhely);

foreach (var csoport in muhelyCsoportok)
{
    Console.WriteLine($"- {csoport.Key}: {csoport.Count()} db ajándék | Összköltség: {csoport.Sum(a => a.GyartasiKoltsegEur)} EUR");
}

var szanraKeszSorok = lista
    .Where(a => a.Becsomagolva)
    .OrderBy(a => a.AjandekNev)
    .Select(a => $"{a.Kod};{a.AjandekNev};{a.Kategoria};{a.SulyGramm};{a.GyartasiKoltsegEur}");

File.WriteAllLines("szanra_kesz_ajandekok.txt", szanraKeszSorok);
Console.WriteLine("A szanra_kesz_ajandekok.txt fájl sikeresen elkészült.");