using System.CommandLine;
using Advent_2025_sharp.days;


var rootCommand = new RootCommand("Advent 2025");

var dayOption = new Option<int>("-day");
var puzzleOption = new Option<int>("-puzzle");
var hardOption = new Option<bool>("-isHard");

rootCommand.Add(dayOption);
rootCommand.Add(puzzleOption);
rootCommand.Add(hardOption);

var commandArgs = rootCommand.Parse(args);

var day = commandArgs.GetValue(dayOption);
var puzzle = commandArgs.GetValue(puzzleOption);
var isHard = commandArgs.GetValue(hardOption);

var data = string.Empty;
if (puzzle == 0)
{
    data = File.ReadAllText($"./data/day{day}/example.txt");
}
else
{
    data = File.ReadAllText($"./data/day{day}/data.txt");
}

Console.WriteLine($"Starting day: {day}, puzzle: {puzzle}, hard: {isHard} ");
var result = string.Empty;
switch (day)
{
    case 6:
        var current = new Day6(data, isHard);
        result = current.DoPuzzle();
        break;
    case 7:
        var day7 = new Day7(data, isHard);
        result = day7.FixTeleporter();
        break;
    case 8:
        var day8 = new Day8(data, isHard);
        result = day8.LinkJunctionBoxes();
        break;
}

Console.WriteLine($"Solution: {result} ");

