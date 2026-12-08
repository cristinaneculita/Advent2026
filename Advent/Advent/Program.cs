using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
//line looks like 1255-1043,1470,628
List<Point> points = new List<Point>();
List<Point> newP = new List<Point>();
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
        else
        {
            var destN = newP.FirstOrDefault(p => p.Source == dest);
            if (destN == null)
            {
                newP.Add(new Point(dest, new List<int> { point.Source }));
            }
            else
            {
                destN.Destinations.Add(point.Source);
            }
        }
    }
}

points.AddRange(newP);

//var possibleCenters = points.Where(p => p.Destinations.Count == 4).ToList();
//var maxscore = 0;
//var maxcenter = possibleCenters[0];
//foreach (var center in possibleCenters)
//{
//    var score = Score(center);
//    if(score > maxscore)
//    {
//        maxscore = score;
//        maxcenter = center;
//    }
//    Console.WriteLine(score);
//}
//1582
//var center = points.FirstOrDefault(p => p.Source == 1582);
//center.X = 0;
//center.Y = 0;
var p1 = points.FirstOrDefault(p => p.Source == 1);
p1.X = 47;
p1.Y = 30;
var p2 = points.FirstOrDefault(p => p.Source == 2);
//p2.X = 29;
//p2.Y= 59;
var p3 = points.FirstOrDefault(p => p.Source == 3);
//p3.X = 56;
//p3.Y = 35;
var p2026 = points.FirstOrDefault(p => p.Source == 2026);

var n = p1.Destinations;


////1: S V E N
//var n0 = points.FirstOrDefault(p => p.Source == n[0]);
//n0.X = p1.X;
//n0.Y = p1.Y - 1;

//var n1 = points.FirstOrDefault(p => p.Source == n[1]);
//n1.X = p1.X - 1;
//n1.Y = p1.Y;

//var n2 = points.FirstOrDefault(p => p.Source == n[2]);
//n2.X = p1.X + 1;
//n2.Y = p1.Y;

//var n3 = points.FirstOrDefault(p => p.Source == n[3]);
//n3.X = p1.X;
//n3.Y = p1.Y + 1;

////2: S E V N
//var n0 = points.FirstOrDefault(p => p.Source == n[0]);
//n0.X = p1.X;
//n0.Y = p1.Y - 1;

//var n1 = points.FirstOrDefault(p => p.Source == n[1]);
//n1.X = p1.X + 1;
//n1.Y = p1.Y;

//var n2 = points.FirstOrDefault(p => p.Source == n[2]);
//n2.X = p1.X - 1;
//n2.Y = p1.Y;

//var n3 = points.FirstOrDefault(p => p.Source == n[3]);
//n3.X = p1.X;
//n3.Y = p1.Y + 1;

//3: N E V S
var n0 = points.FirstOrDefault(p => p.Source == n[0]);
n0.X = p1.X;
n0.Y = p1.Y + 1;

var n1 = points.FirstOrDefault(p => p.Source == n[1]);
n1.X = p1.X + 1;
n1.Y = p1.Y;

var n2 = points.FirstOrDefault(p => p.Source == n[2]);
n2.X = p1.X - 1;
n2.Y = p1.Y;

var n3 = points.FirstOrDefault(p => p.Source == n[3]);
n3.X = p1.X;
n3.Y = p1.Y - 1;

////4: N V E S
//var n0 = points.FirstOrDefault(p => p.Source == n[0]);
//n0.X = p1.X;
//n0.Y = p1.Y + 1;

//var n1 = points.FirstOrDefault(p => p.Source == n[1]);
//n1.X = p1.X - 1;
//n1.Y = p1.Y;

//var n2 = points.FirstOrDefault(p => p.Source == n[2]);
//n2.X = p1.X + 1;
//n2.Y = p1.Y;

//var n3 = points.FirstOrDefault(p => p.Source == n[3]);
//n3.X = p1.X;
//n3.Y = p1.Y - 1;


////5: E N S V
//var n0 = points.FirstOrDefault(p => p.Source == n[0]);
//n0.X = p1.X +1;
//n0.Y = p1.Y;

//var n1 = points.FirstOrDefault(p => p.Source == n[1]);
//n1.X = p1.X ;
//n1.Y = p1.Y + 1;

//var n2 = points.FirstOrDefault(p => p.Source == n[2]);
//n2.X = p1.X;
//n2.Y = p1.Y-1;

//var n3 = points.FirstOrDefault(p => p.Source == n[3]);
//n3.X = p1.X-1;
//n3.Y = p1.Y;

////6: V S N E
//var n0 = points.FirstOrDefault(p => p.Source == n[0]);
//n0.X = p1.X - 1;
//n0.Y = p1.Y;

//var n1 = points.FirstOrDefault(p => p.Source == n[1]);
//n1.X = p1.X;
//n1.Y = p1.Y - 1;

//var n2 = points.FirstOrDefault(p => p.Source == n[2]);
//n2.X = p1.X;
//n2.Y = p1.Y + 1;

//var n3 = points.FirstOrDefault(p => p.Source == n[3]);
//n3.X = p1.X + 1;
//n3.Y = p1.Y;

////7: V N S E
//var n0 = points.FirstOrDefault(p => p.Source == n[0]);
//n0.X = p1.X - 1;
//n0.Y = p1.Y;

//var n1 = points.FirstOrDefault(p => p.Source == n[1]);
//n1.X = p1.X;
//n1.Y = p1.Y + 1;

//var n2 = points.FirstOrDefault(p => p.Source == n[2]);
//n2.X = p1.X;
//n2.Y = p1.Y - 1;

//var n3 = points.FirstOrDefault(p => p.Source == n[3]);
//n3.X = p1.X + 1;
//n3.Y = p1.Y;

////8: E S N V
//var n0 = points.FirstOrDefault(p => p.Source == n[0]);
//n0.X = p1.X + 1;
//n0.Y = p1.Y;

//var n1 = points.FirstOrDefault(p => p.Source == n[1]);
//n1.X = p1.X;
//n1.Y = p1.Y - 1;

//var n2 = points.FirstOrDefault(p => p.Source == n[2]);
//n2.X = p1.X;
//n2.Y = p1.Y + 1;

//var n3 = points.FirstOrDefault(p => p.Source == n[3]);
//n3.X = p1.X - 1;
//n3.Y = p1.Y;
List<Point> withDimN = new List<Point>();
withDimN.Add(p1);
withDimN.Add(n0);
withDimN.Add(n1);
withDimN.Add(n2);
withDimN.Add(n3);


while (withDimN.Count != points.Count)
{
    //check if withDimN has duplicates
    foreach (var point in withDimN)
    {
        var duplicates = withDimN.Where(p => p.Source == point.Source).ToList();
        if (duplicates.Count > 1)
        {
            Console.WriteLine("Duplicate found: " + point.Source);
        } 
        duplicates = withDimN.Where(p => p.X == point.X && p.Y == point.Y).ToList();
        if (duplicates.Count > 1)
        {
            Console.WriteLine("Duplicate found: " + point.X + "," + point.Y);
        }
    }
    Console.WriteLine(withDimN.Count);
    if (p1.X != int.MinValue && p1.Y != int.MinValue && p2.X != int.MinValue && p2.Y != int.MinValue && p3.X != int.MinValue && p3.Y != int.MinValue)
    {
        break;
    }
    foreach (var point in points)
    {
        if (point.X == int.MinValue || point.Y == int.MinValue)
        {
            if (Has2NWIthValues(point))
            {
                // CalculateXY(point);
                withDimN.Add(point);
            }
        }

        if (Has3Neith(point))
        {
           // withDimN.Add(point);
        }



    }
}

bool Has3Neith(Point point)
{
    var d = point.Destinations;
    var nd = d.Select(dest => points.FirstOrDefault(p => p.Source == dest)).Where(p => p != null && p.X != int.MinValue && p.Y != int.MinValue).ToList();
    if (nd.Count == 3 && point.Destinations.Count == 4)
    {
        var noD = d.Select(dest => points.FirstOrDefault(p => p.Source == dest)).Where(p => p != null && p.X == int.MinValue && p.Y == int.MinValue).ToList();
        var n = noD.FirstOrDefault();
        nd=nd.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();
        if (n.X == int.MinValue && n.Y == int.MinValue)
        {
            //n.X = nd[0].X + (nd[1].X - nd[0].X) + (nd[2].X - nd[0].X);
            //n.Y = nd[0].Y + (nd[1].Y - nd[0].Y) + (nd[2].Y - nd[0].Y);
            if (nd[0].X == nd[1].X)
            {
                n.X = nd[0].X - 1;
                n.Y = (nd[0].Y + nd[1].Y) / 2;
                withDimN.Add(n);
            }
            else if (nd[1].X == nd[2].X)
            {
                n.X = nd[1].X + 1;
                n.Y = (nd[1].Y + nd[2].Y) / 2;
                withDimN.Add(n);
            }
            else if (nd[0].Y == nd[1].Y)
            {
                n.Y = nd[0].Y - 1;
                n.X = (nd[0].X + nd[1].X) / 2;
                withDimN.Add(n);
            }
            else if (nd[1].Y == nd[2].Y)
            {
                n.Y = nd[1].Y + 1;
                n.X = (nd[1].X + nd[2].X) / 2;
                withDimN.Add(n);
            }
            return true;
        }
        return false;
    }
    return false;
}

void CalculateXY(Point point)
{

}

bool Has2NWIthValues(Point point)
{
    var n = point.Destinations;
    var nn = new Point[4];
    nn[0] = points.FirstOrDefault(p => p.Source == n[0]);
    nn[1] = points.FirstOrDefault(p => p.Source == n[1]);
    nn[2] = n.Count > 2 ? points.FirstOrDefault(p => p.Source == n[2]) : null;
    nn[3] = n.Count > 3 ? points.FirstOrDefault(p => p.Source == n[3]) : null;
    var vecinicuval = nn.Where(p => p != null && p.X != int.MinValue && p.Y != int.MinValue).ToList();
    //i want vecicuval to be randomy ordered
    vecinicuval.OrderBy(p => Guid.NewGuid()).ToList();
    if (n.Count <= 3)
        return false;

    if (vecinicuval.Count >= 2 && point.X == int.MinValue)
    {
        //VN
        if (vecinicuval[0].X == vecinicuval[1].X - 1 && vecinicuval[0].Y == vecinicuval[1].Y - 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[1].X && item.Y == vecinicuval[0].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }
            return true;
        }

        //NE
        if (vecinicuval[0].X == vecinicuval[1].X + 1 && vecinicuval[0].Y == vecinicuval[1].Y - 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[0].X && item.Y == vecinicuval[1].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }
            return true;
        }


        //NS
        if (vecinicuval[0].X == vecinicuval[1].X && vecinicuval[0].Y == vecinicuval[1].Y - 2)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[0].X && item.Y == vecinicuval[1].Y - 1)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[0].Y - 1;
                return true;
            }

            return false;
        }


        //SE
        if (vecinicuval[0].X == vecinicuval[1].X + 1 && vecinicuval[0].Y == vecinicuval[1].Y + 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[0].X && item.Y == vecinicuval[1].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }

            return true;
        }

        //SV
        if (vecinicuval[0].X == vecinicuval[1].X - 1 && vecinicuval[0].Y == vecinicuval[1].Y + 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[0].X && item.Y == vecinicuval[1].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }

            return true;
        }

        //SN
        if (vecinicuval[0].X == vecinicuval[1].X && vecinicuval[0].Y == vecinicuval[1].Y + 2)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[0].X && item.Y == vecinicuval[1].Y + 1)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[0].Y + 1;
                return true;
            }


            return false;
        }

        //EV
        if (vecinicuval[0].X == vecinicuval[1].X - 2 && vecinicuval[0].Y == vecinicuval[1].Y)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[1].X - 1 && item.Y == vecinicuval[0].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X - 1;
                point.Y = vecinicuval[0].Y;
                return true;
            }


            return false;
        }

        //ES
        if (vecinicuval[0].X == vecinicuval[1].X - 1 && vecinicuval[0].Y == vecinicuval[1].Y - 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[1].X && item.Y == vecinicuval[0].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }

            return true;
        }

        //EN
        if (vecinicuval[0].X == vecinicuval[1].X - 1 && vecinicuval[0].Y == vecinicuval[1].Y + 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[1].X && item.Y == vecinicuval[0].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }

            return true;
        }

        //VE
        if (vecinicuval[0].X == vecinicuval[1].X + 2 && vecinicuval[0].Y == vecinicuval[1].Y)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[1].X + 1 && item.Y == vecinicuval[1].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X + 1;
                point.Y = vecinicuval[1].Y;
                return true;
            }


            return false;
        }

        //VN
        if (vecinicuval[0].X == vecinicuval[1].X + 1 && vecinicuval[0].Y == vecinicuval[1].Y + 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[1].X && item.Y == vecinicuval[0].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }



            return true;
        }
        //VS
        if (vecinicuval[0].X == vecinicuval[1].X + 1 && vecinicuval[0].Y == vecinicuval[1].Y - 1)
        {
            //findcommonneighbor
            var found = false;
            foreach (var item in points)
            {
                if (item.X == vecinicuval[1].X && item.Y == vecinicuval[0].Y)
                { found = true; break; }
            }

            if (!found && point.X == int.MinValue)
            {
                point.X = vecinicuval[1].X;
                point.Y = vecinicuval[0].Y;
            }
            else if (point.X == int.MinValue)
            {
                point.X = vecinicuval[0].X;
                point.Y = vecinicuval[1].Y;
            }

            return true;
        }
        return false;
    }
    return false;
}

//p2.X = 29;
//p2.Y= 59;
//p3.X = 56;
//p3.Y = 35;
if (p2.X == 29 && p2.Y == 59 && p3.X == 56 && p3.Y == 35)
{
    Console.WriteLine(p2026.X.ToString() + "," + p2026.Y.ToString());
}
else
    Console.WriteLine("not this");





Console.WriteLine();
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
            if (item.Destinations.Count == 2 && !item.Considered)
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
    public int X { get; set; }
    public int Y { get; set; }
    public Point(int s, List<int> d)
    {
        Source = s;
        Destinations = d;
        Considered = false;
        X = int.MinValue;
        Y = int.MinValue;
    }
}