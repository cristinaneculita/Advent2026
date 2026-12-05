using System.Security.Cryptography;

string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
var dictionary = new Dictionary<int, int>();
int total = 0;
List<char[]> car= new List<char[]>();
var all = 0;
for (int i = 0; i < l; i++)
{
    car.Add(lines[i].ToCharArray());
    all += lines[i].Count();
}

char[] carall = new char[0];
for (int i = 0; i < l; i++)
{
    carall = carall.Concat(lines[i].ToCharArray()).ToArray();
}

//foreach (var item in car)
//{
//    int len = 1;
//    while(!CanItBe(item, len))
//    {
//        len++;
//    }
//    total += len;
//    Console.WriteLine(len);

//}
int len = 1;
while (!CanItBe(carall, len))
{
    len++;
}
total += len;
Console.WriteLine(len);

bool CanItBe(char[] rand, int len)
{
    var solid = rand.Count(c => !c.Equals('?'));
    if (solid == 0 || solid == 1)
        return true;
    var cate = rand.Count()/ len;
    var rest = rand.Count() % len;
    if (rest != 0)
        cate++;
    for (int i = 0; i < cate; i++)
    {
        for (int k = i+1; k < cate; k++)
        {
            for (int j = 0; j < len; j++)
            {   if (k * len + j >= rand.Count())
                    break;
                if (j + i *len >= rand.Count())
                    break;
                if (!Same(rand[j+i*len], rand[k * len + j]))
                    return false;
            }
           
        }
    }


    return true;
}

bool Same(char v1, char v2)
{
    if (v1 == v2)
        return true;
    if(v1 == '?' || v2 == '?')
        return true;
    return false;
}

Console.WriteLine(total);

Console.ReadKey();

