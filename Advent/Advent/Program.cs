using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
List<Point> points = new List<Point>();

foreach (var line in lines)
{
    var parts = line.Split(" ");
    points.Add(new Point(parts[0], int.MinValue, int.MinValue));
}
foreach (var line in lines)
{
    //GK is at 18911,19083
    if(line.Contains(" is at"))
    {
        var parts = line.Split(" ");
        var x = int.Parse(parts[3].Split(",")[0]);
        var y = int.Parse(parts[3].Split(",")[1]);
        var p = points.FirstOrDefault(p => p.Name == parts[0]);
        p.X = x;   
        p.Y= y;
    }
   // DJTRJG is between KRTRP and NG
   if(line.Contains(" is between"))
    {
        var parts = line.Split(" ");
        var p1 = points.FirstOrDefault(p => p.Name == parts[3]);
        var p2 = points.FirstOrDefault(p => p.Name == parts[5]);
        var p = points.FirstOrDefault(p => p.Name == parts[0]);
        p.Between = (p1, p2);
    }
    //DNWPPK is +8,-306 from TQ
    if(line.Contains(" is +") || line.Contains(" is -"))
    {
        var parts = line.Split(" ");
        var p1 = points.FirstOrDefault(p => p.Name == parts[4]);
        var xShift = int.Parse(parts[2].Split(",")[0]);
        var yShift = int.Parse(parts[2].Split(",")[1]);
        var p = points.FirstOrDefault(p => p.Name == parts[0]);
        p.From = p1;
        p.XShift = xShift;
        p.YShift = yShift;
    }
}

var shovel = points.FirstOrDefault(p => p.Name == "SHOVEL");
while (shovel.X == int.MinValue)
{
    var current = shovel;
    FindCoord(current);
}
var xx = points.FirstOrDefault(p => p.Name == "X");
while(xx.X == int.MinValue)
{
    var current = xx;
    FindCoord(current);
}

Console.WriteLine(xx.X.ToString()+","+xx.Y.ToString());
//Console.WriteLine(shovel.X.ToString()+","+shovel.Y.ToString());
void FindCoord(Point current)
{
    if(current.X != int.MinValue)
    {
        return;
    }
    if(current.Between.Item1 != null && current.Between.Item2 != null)
    {
        FindCoord(current.Between.Item1);
        FindCoord(current.Between.Item2);
        current.X = (current.Between.Item1.X + current.Between.Item2.X) / 2;
        current.Y = (current.Between.Item1.Y + current.Between.Item2.Y) / 2;
    }
    else if (current.From != null)
    {
        FindCoord(current.From);
        current.X = current.From.X + current.XShift;
        current.Y = current.From.Y + current.YShift;
    }
}

//Console.WriteLine(points.Count);

public class Point {
    public string Name { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public Point? From { get; set; }
    public int XShift { get; set; }
    public int YShift { get; set; }
    public (Point?,Point?) Between { get; set; }
    public Point(string name, int x, int y, Point from = null, int xShift = 0, int yShift = 0, (Point, Point) between = default)
    {
        Name = name;
        X = x;
        Y = y;
        From = from;
        XShift = xShift;
        YShift = yShift;
        Between = between;
    }
}