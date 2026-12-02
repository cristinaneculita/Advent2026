string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
var dictionary = new Dictionary<int, int>();
List<char> car;
//for (int i = 0; i < l; i++)
//{
    car = lines[0].ToCharArray().ToList();
//}
long travel = 0;
var repeatedc = "roygbv";
var indexOld = 0;
var indexNew = 0;
bool first = true;
int less = 0;
while (car.Any(e=>e.Equals('r')))
{
    var c = car.First(e => e.Equals('r'));
    travel += 6;
    car.Remove(c);
    first = false;
}
if (first)
    less++;
first = true;
while (car.Any(e => e.Equals('v')))
{
    var c = car.First(e => e.Equals('v'));
    if (first)
    {
        travel += 5 - less; ;
        first = false;
    }
    else
        travel += 6;
    car.Remove(c);
    less = 0;
}
if (first)
    less++;
first = true;
while (car.Any(e => e.Equals('b')))
{
   
    var c = car.First(e => e.Equals('b'));
    if (first)
    {
        travel += 5-less;
        first = false;
    }
    else
        travel += 6;
    car.Remove(c);
    less = 0;
}
if (first)
    less++;
first = true;
while (car.Any(e => e.Equals('g')))
{

    var c = car.First(e => e.Equals('g'));
    if (first)
    {
        travel += 5 - less;
        first = false;
    }
    else
        travel += 6;
    car.Remove(c);
    less = 0;
}
if (first)
    less++;
first = true;
while (car.Any(e => e.Equals('y')))
{
   
    var c = car.First(e => e.Equals('y'));
    if (first)
    {
        travel += 5 - less;
        first = false;
    }
    else
        travel += 6;
    car.Remove(c);
    less = 0;
}
if (first)
    less++;
first = true;
while (car.Any(e => e.Equals('o')))
{
    
    var c = car.First(e => e.Equals('o'));
    if (first)
    {
        travel += 5 - less;
        first = false;
    }
    else
        travel += 6;
    car.Remove(c);
    less = 0;
}


Console.WriteLine(travel);

Console.ReadKey();