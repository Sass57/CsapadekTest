List<byte> csapadek = new List<byte> { };

csapadek = File.ReadAllLines("C:\\adatok\\csapadek.txt").Select(sor => Convert.ToByte(sor)).ToList();


foreach (var item in csapadek)
{
    Console.Write($"{item}, ");
}

if (csapadek.Count > 365)
{
    Console.WriteLine("Nincs ennyi nap egy évben!");
}
else
    Console.WriteLine("A napok száma helyes!");

