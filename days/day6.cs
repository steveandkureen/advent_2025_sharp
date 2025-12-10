using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace Advent_2025_sharp.days
{
    internal class CephMath
    {
        public List<long> Numbers { get; set; }
        public string Operator { get; set; } = string.Empty;
        public int StartColumn { get; set; }

        public CephMath(int numberCapacity)
        {
            Numbers = new List<long>(numberCapacity);
            for (var i = 0; i < numberCapacity; i++)
            {
                Numbers.Add(0);
            }
        }
    }
    internal class Day6
    {
        public string Data { get; set; }
        public bool IsHard { get; }
        public List<CephMath> Problems { get; set; } = new List<CephMath>();

        public Day6(string data, bool isHard)
        {
            Data = data;
            IsHard = isHard;
        }

        public string DoPuzzle()
        {
            ReadProblems();
            return DoTheMath();
        }

        private string DoTheMath()
        {
            long result = 0;
            foreach (var prob in Problems)
            {
                if (prob.Operator == "+")
                {
                    prob.Numbers.ForEach(n => Console.Write($"{n} "));
                    result += prob.Numbers.Sum();
                    Console.Write($" = {prob.Numbers.Sum()} : {result}\n");
                }
                else
                {
                    prob.Numbers.ForEach(n => Console.Write($"{n} "));
                    result += prob.Numbers.Aggregate((a, b) => a * b);
                    Console.Write($" = {prob.Numbers.Aggregate((a, b) => a * b)} : {result}\n");
                }
            }
            return result.ToString();
        }
        private void ReadProblems()
        {
            var lines = Data.Split("\n");
            var lineCount = lines.Count();

            // fine the operators
            var index = 0;
            var startIndex = 0;
            var endIndex = 0;
            foreach (var c in lines[lineCount - 1])
            {
                if (c != ' ')
                {
                    endIndex = index;
                    if (endIndex != 0)
                    {
                        var prob = IsHard ? ParseProblemHard(lines, startIndex, endIndex, lineCount) : ParseProblem(lines, startIndex, endIndex, lineCount);
                        Problems.Add(prob);
                    }
                    startIndex = index;
                }
                index++;
            }
            var lastProb = IsHard ? ParseProblemHard(lines, startIndex, lines[0].Length, lineCount) : ParseProblem(lines, startIndex, lines[0].Length - 1, lineCount);
            Problems.Add(lastProb);
        }

        private CephMath ParseProblem(string[] lines, int startIndex, int endIndex, int lineCount)
        {
            var newProb = new CephMath(lineCount - 1);
            newProb.Operator = lines[lineCount - 1][startIndex].ToString();
            for (var i = startIndex; i < endIndex; i++)
            {
                for (var line = 0; line < lineCount - 1; line++)
                {
                    var n = lines[line][i];
                    if (n != ' ')
                    {
                        newProb.Numbers[line] = (newProb.Numbers[line] * 10) + int.Parse(n.ToString());
                    }
                }
            }
            return newProb;
        }
        private CephMath ParseProblemHard(string[] lines, int startIndex, int endIndex, int lineCount)
        {
            var newProb = new CephMath(endIndex - startIndex - 1);
            newProb.Operator = lines[lineCount - 1][startIndex].ToString();
            for (var line = 0; line < lineCount - 1; line++)
            {
                for (var i = startIndex; i < endIndex - 1; i++)
                {
                    var n = lines[line][i];
                    if (n != ' ')
                    {
                        newProb.Numbers[i - startIndex] = (newProb.Numbers[i - startIndex] * 10) + int.Parse(n.ToString());
                    }
                }
            }
            return newProb;
        }
    }
}
