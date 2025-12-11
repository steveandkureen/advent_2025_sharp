

using System.Runtime.CompilerServices;

namespace Advent_2025_sharp.days;

internal class JunctionBox
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Z { get; set; }
    public List<double> Distances { get; set; } = new List<double>();
    public override string ToString()
    {
        return $"{X}, {Y}, {Z}";
    }

    public double FindDistance(JunctionBox b)
    {
        return Math.Sqrt((X - b.X)^2 + (Y - b.Y)^2 + (Z - b.Z)^2);
    }
}

internal class Vector3
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public double this[int index]
    {
        get { switch (index)
            {
                case 0:
                return X;
                case 1:
                return Y;
                case 2:
                return Z;
                default:
                throw new InvalidOperationException("invalid index");
            }
        }
        set { switch (index)
            {
                case 0:
                X = value;
                break;
                case 1:
                Y = value;
                break;
                case 2:
                Z = value;
                break;
                default:
                throw new InvalidOperationException("invalid index");
            }
        }
    }
    public Vector3(double x, double y, double z)
    {
       X = x;
       Y = y;
       Z = z; 
    }
}

internal class Day8
{
   public string Data { get; set; }
   public bool IsHard { get; set; }
   public List<JunctionBox> Boxes { get; set; } = new List<JunctionBox>();
   public int LinkCount { get; set; } = 10;
    public List<Vector3> Links {get; set;} = new List<Vector3>();
    public Day8(string data, bool isHard)
    {
        Data = data;
        IsHard = isHard;
        if (IsHard) {
            LinkCount = 1000;
        }
    }

    public string LinkJunctionBoxes()
    {
        ReadInBoxes();
        for (var i = 0; i< LinkCount; i++)
        {
           Links.Add(new Vector3(-1, -1, Int64.MaxValue)); 
        }
        FindShortestLinks();
        return "";
    }

    public void FindShortestLinks()
    {
        for (var j1 = 0; j1 < Boxes.Count; j1++)
        {
            for (var j2 = 0; j2 < Boxes.Count; j2++)
            {
                for (var l = 0; l < LinkCount; l++)
                {
                    if (Boxes[j1].Distances[j2] < Links[l][2])
                    {
                        var temp = Links[l];
                        for (var ln = l; ln < LinkCount -1; ln++)
                        {
                            temp = Links[ln + 1];
                            Links[ln + 1] = Links[ln]; 
                        }
                        Links[l] = new Vector3(j1,j2,Boxes[j1].Distances[j2]);
                        break;
                    }
                    else if ((Links[1].X == j1 && Links[l].Y == j2) 
                            || (Links[1].X == j2 && Links[l].Y == j1))
                    {
                        break;
                    }
                }
            }
        }
    }

    private void ReadInBoxes()
    {
        foreach (var line in Data.Split("\n"))
        {
            var parts = line.Split(",");
            if (parts.Length != 3)
            {
                Console.WriteLine("Couldn't parse data");
                throw new InvalidDataException("Couldn't parse junction boxes");
            }
            var box = new JunctionBox() {X = int.Parse(parts[0]), Y = int.Parse(parts[1]), Z = int.Parse(parts[2])};
            var i =0;
            foreach (var b in Boxes)
            {
                b.Distances.Add(b.FindDistance(box));
                box.Distances.Add(box.FindDistance(b));
            }
            Boxes.Add(box);
            Console.WriteLine(box);
        }
        Console.WriteLine($"Read Boxes: {Boxes.Count()}");
    }
}
