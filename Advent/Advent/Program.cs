using System.Security.Cryptography;
using System.Text;

string[] lines = File.ReadAllLines("input.txt");

//var l = lines.Length;

long Apply(long termen, int operation)
{
    switch (operation)
    {
        case 0://[/3]
            return termen / 3;
        case 1://[*5]
            return termen * 5 < 10000 ? termen * 5 : termen;
        case 2://[*8]
            return termen * 8 < 10000 ? termen * 8 : termen;
        case 3://bksp
            return termen / 10;
        case 4://[9]
            return termen * 10 + 9 < 10000 ? termen * 10 + 9 : termen;
        case 5://[1->9]
            return  int.Parse(termen.ToString().Replace("1", "9"));
        case 6://[2]
            return termen * 10 + 2 < 10000 ? termen * 10 + 2 : termen;
        case 7://[oct]
            return Convert.ToInt64(Convert.ToString(termen, 8)) <10000 ? Convert.ToInt64(Convert.ToString(termen, 8)) : termen;
        case 8://[0->3]
            return int.Parse(termen.ToString().Replace("0", "3"));
        default:
            throw new Exception("Invalid operation");
    }
    return 0;
}

long total = 0;
List<long> results = new List<long>();

for (int i = 0; i < 9; i++)
{
    var r = Apply(0, i);
    if (!results.Contains(r))
    {
        results.Add(r);
        total += r;
    }
}
Console.WriteLine("1:", total);
for (int i = 0; i < 9; i++)
{
    for (int j = 0; j < 9; j++)
    {
        var r = Apply(Apply(0, i), j);
        if (!results.Contains(r))
        {
            results.Add(r);
            total += r;
        }
    }
}
Console.WriteLine("2:", total);
for (int i = 0; i < 9; i++)
{
    for (int j = 0; j < 9; j++)
    {
        for (int k = 0; k < 9; k++)
        {
            var r = Apply(Apply(Apply(0, i), j), k);
            if (!results.Contains(r))
            {
                results.Add(r);
                total += r;
            }
        }
    }
}
Console.WriteLine("3: ",total);
var adaugat = true;
var ture = 3;
while (adaugat)
{
    adaugat = false;
    ture++;
    Console.WriteLine(ture);
    var tempcol = results.ToList();
    foreach (var item in tempcol)
    {
        for (int i = 0; i < 9; i++)
        {
            var r = Apply(item, i);
            if (!results.Contains(r))
            {
                adaugat = true;
                results.Add(r);
                total += r;
            }
        }
    }
   
}

Console.WriteLine(total);
Console.ReadKey();

