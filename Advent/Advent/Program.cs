string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
var dictionary = new Dictionary<int, int>();
char[] car;
//for (int i = 0; i < l; i++)
//{
    car = lines[0].ToCharArray();
//}
long travel = 0;
var repeatedc = "roygbv";
var indexOld = 0;
var indexNew = 0;
for (int i = 0; i < car.Length; i++)
{
    indexNew = repeatedc.IndexOf(car[i],indexOld+1);
    var steps = 0;
    if (indexNew > 0)
    {
        steps = indexNew - indexOld;
        indexOld = indexNew;
    }
    else
    {
        indexNew = repeatedc.IndexOf(car[i],0);
        steps = 6 - indexOld + indexNew;
        indexOld = indexNew;
    }
    travel += steps;
}
Console.WriteLine(travel);

Console.ReadKey();