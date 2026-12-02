string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
var dictionary = new Dictionary<int, int>();
for (int i = 0; i < l; i++)
{
   var number = int.Parse(lines[i]);
   if (dictionary.ContainsKey(number))
   {
       dictionary[number]++;
   }
   else
   {
       dictionary[number] = 1;
   }
}
var sorted = dictionary.OrderByDescending(x => x.Value).ToList();
var rez = sorted[0].Key * sorted[1].Key * sorted[2].Key;
var sorted2 = dictionary.OrderBy(x => x.Value).ToList();
var rez2 = sorted2[0].Key * sorted2[1].Key * sorted2[2].Key;


Console.WriteLine(rez2);
Console.ReadKey();