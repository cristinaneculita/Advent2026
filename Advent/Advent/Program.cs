using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
//line looks like 1255-1043,1470,628
List<Point> points = new List<Point>();

foreach (var line in lines)
{
    var parts = line.Split('-');
    var dest = parts[1].Split(',').Select(x => int.Parse(x)).ToList();
    points.Add(new Point(int.Parse(parts[0]), dest));
}
foreach (var point in points)
{
    foreach (var dest in point.Destinations)
    {
        var destPoint = points.FirstOrDefault(p => p.Source == dest);
        if (destPoint != null)
        {
            if (!destPoint.Destinations.Contains(point.Source))
            {
                destPoint.Destinations.Add(point.Source);
            }
        }
    }
}



var possibleCenters = points.Where(p => p.Destinations.Count == 4).ToList();
var maxscore = 0;
var maxcenter = possibleCenters[0];
foreach (var center in possibleCenters)
{
    var score = Score(center);
    if(score > maxscore)
    {
        maxscore = score;
        maxcenter = center;
    }
    Console.WriteLine(score);
}

Console.WriteLine(maxcenter.Source);
Console.ReadKey();
int Score(Point p)
{
    var list = new List<Point>();
    foreach (var point in points)
    {
        point.Considered = false;
    }
    var tempPoint = new Point(p.Source, p.Destinations);
    list.Add(tempPoint);
    int score = 0;
    int pasi = 0;
    bool added = true;
    while (added)
    {
        added = false;
        var tempList = new List<Point>(list);
        foreach (var item in tempList)
        {
            if (item.Destinations.Count > 2 && !item.Considered)
            {
                score += item.Destinations.Count;
                foreach (var dest in item.Destinations)
                {
                    var destPoint = points.FirstOrDefault(p => p.Source == dest);
                    if (destPoint != null && !list.Any(p => p.Source == destPoint.Source))
                    {
                        list.Add(destPoint);
                        added = true;
                    }
                }
                item.Considered = true;
                added = true;
                pasi++;
            }
            if(item.Destinations.Count == 2 && !item.Considered)
            {
                return score;
            }

        }
    }
    return score;
}
public class Point
{
    public int Source { get; set; }
    public List<int> Destinations { get; set; }
    public bool Considered { get; set; }
    public Point(int s, List<int> d)
    {
        Source = s;
        Destinations = d;
        Considered = false;
    }
}