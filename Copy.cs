var points = new List<Point>();
points.Add(new Point { X = 1 });
var p = points[0];
p.X = 5;
Console.WriteLine(points[0].X);

struct Point
{
    public int X;
}
