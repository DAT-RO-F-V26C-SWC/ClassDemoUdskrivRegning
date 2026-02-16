// See https://aka.ms/new-console-template for more information


const int VinylPris = 159;
const int CDPris = 129;
const int FragtPris = 170;

const int Rabat = 10; // procent


// indlæser antal vinyler,cder + fragt
Console.Write(" Antal Vinyler ");
string vinylStr = Console.ReadLine();
int vinyler = int.Parse(vinylStr);

Console.Write(" Antal CDer ");
string cdStr = Console.ReadLine();
int cder = int.Parse(cdStr);

Console.Write(" Ønsker du fragt ja/nej ");
string fragt = Console.ReadLine();




// udskriver pris for vinyler + CDer
Console.WriteLine();
int samletPrisVinyler = vinyler * VinylPris;
Console.WriteLine("antal vinyler " + vinyler + " samlet pris " + samletPrisVinyler);
int samletPrisCDer = cder * CDPris;
Console.WriteLine("antal cder " + cder + " samlert pris "  + samletPrisCDer);


// udregn samlet pris
double totalPris = samletPrisVinyler + samletPrisCDer;
 // er der rabat?
 if (vinyler >= 3 || cder >= 4)
{
    totalPris = totalPris - (totalPris * Rabat / 100);
}

 // er der fragt
 if( fragt == "ja")
{
    totalPris = totalPris + FragtPris;
}


Console.WriteLine("Samlet pris = " + totalPris);