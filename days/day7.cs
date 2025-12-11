

using System.Data;
using System.Drawing;

namespace Advent_2025_sharp.days
{

    internal class Day7
    {
        public string Data { get; set; } = string.Empty;
        public char[][] Map { get; set; }
        public bool IsHard { get; }
        public Dictionary<Point, long> Cache = new Dictionary<Point, long>();
        public Day7(string data, bool isHard)
        {
            Data = data;
            IsHard = isHard;
            Map = CreateMap();
        }

        private char[][] CreateMap()
        {
            var lines = Data.Split("\n");
            var Map = new char[lines.Count()][];
            var i = 0;
            foreach (var line in lines)
            {
                Map[i] = line.ToArray();
                i++;
            }
            return Map;
        }

        public string FixTeleporter()
        {
            if (IsHard)
            {
                var tachyon = new List<int>();
                for (long i = 0; i < Map.Count(); i++)
                {
                    tachyon.Add(-1);
                }
                return FixTeleporterHard(tachyon, 1, 0).ToString();
            }
            return FixTeleporterEasy();
        }

        public long FixTeleporterHard(List<int> tachyon, int row, long splits)

        {
            for (var r = row; r < Map.Count(); r++)
            {
                for (var c = 0; c < Map[r].Length; c++)
                {
                    if (Map[r - 1][c] == 'S')
                    {
                        tachyon[r] = c;
                        break;
                    }
                    else if (tachyon[r - 1] == c)
                    {
                        if (Map[r][c] == '.')
                        {
                            tachyon[r] = c;
                            if (r == Map.Length - 1)
                            {
                                //OutputMap(Map, tachyon);
                                splits++;
                            }
                        }
                        else
                        {
                            if (Cache.ContainsKey(new Point(r,c)))
                            {
                                Console.WriteLine($"Cache Used: {Cache[new Point(r,c)]}");
                                return splits + Cache[new Point(r,c)];
                            }
                            long newSplits = 0;
                            if (c > 0)
                            {
                                var left = tachyon.ToArray().ToList();
                                left[r] = (c - 1);
                                newSplits = FixTeleporterHard(left, r + 1, splits);
                            }
                            if (c < Map[r].Length - 1)
                            {
                                var right = tachyon.ToArray().ToList();
                                right[r] = (c + 1);
                                newSplits = FixTeleporterHard(right, r + 1, newSplits);
                            }
                            if (r == Map.Length - 1)
                            {
                                //OutputMap(Map, tachyon);
                                newSplits++;
                            }
                            if (newSplits != splits)
                            {
                                Cache.Add(new Point(r, c), newSplits - splits );
                                splits = newSplits;
                            }
                            break;
                        }
                    }
                }
            }
            return splits;
        }

        private void OutputMap(char[][] map, List<long> tachyon)
        {
            for (var r = 0; r < Map.Count(); r++)
            {
                for (var c = 0; c < Map[r].Count(); c++)
                {
                    if (tachyon[r] == c)
                    {
                        Console.Write($"|");
                    }
                    else
                    {
                        Console.Write($"{Map[r][c]}");
                    }
                }
                Console.Write($"\n");
            }
        }

        public string FixTeleporterEasy()
        {
            var splits = 0;
            var lines = Data.Split("\n");
            var start = FindStartPoint(lines.First());
            for (var r = 1; r < Map.Count(); r++)
            {
                for (var c = 0; c < Map[r].Length; c++)
                {
                    if (start.X == r - 1 && start.Y == c)
                    {
                        Map[r][c] = '|';
                    }
                    else if (Map[r - 1][c] == '|')
                    {
                        if (Map[r][c] == '.')
                        {
                            Map[r][c] = '|';
                        }
                        else if (Map[r][c] == '^')
                        {
                            splits++;
                            if (c > 0)
                            {
                                Map[r][c - 1] = '|';
                            }
                            if (c < Map[r].Length - 1)
                            {
                                Map[r][c + 1] = '|';
                            }
                        }
                    }
                }
            }
            return splits.ToString();
        }

        private Point FindStartPoint(string line)
        {
            var i = 0;
            foreach (var c in line.ToArray())
            {
                if (c == 'S')
                {
                    return new Point(0, i);
                }
                i++;
            }
            Console.WriteLine("No start found");
            throw new InvalidOperationException("No start polong found");
        }
    }
}