// ReSharper disable RedundantUsingDirective
using AdventOfCode3000.Day1;
using AdventOfCode3000.Day10;
using AdventOfCode3000.Day11;
using AdventOfCode3000.Day12;
using AdventOfCode3000.Day2;
using AdventOfCode3000.Day3;
using AdventOfCode3000.Day4;
using AdventOfCode3000.Day5;
using AdventOfCode3000.Day6;
using AdventOfCode3000.Day7;
using AdventOfCode3000.Day8;
using AdventOfCode3000.Day9;
using AdventOfCode3000.Util;

var problems = new Day1Problems();
DoAllProblems(problems);
return;


void DoAllProblems(Problems probs)
{
  TryPrintResult(probs.Problem1TestInput, "Problem 1 Test Input");
  TryPrintResult(probs.Problem1FullInput, "Problem 1 Full Input");
  TryPrintResult(probs.Problem2TestInput, "Problem 2 Test Input");
  TryPrintResult(probs.Problem2FullInput, "Problem 2 Full Input");
}

void TryPrintResult(Func<string> attempter, string description)
{
  Console.WriteLine($"[{DateTime.Now:O}] {description} starting...");
  try
  {
    var result = attempter();

    Console.WriteLine($"[{DateTime.Now:O}] {description}:");
    Console.WriteLine($"[{DateTime.Now:O}] {result}");
  }
  catch (NotImplementedException)
  {
    Console.WriteLine($"[{DateTime.Now:O}] {description} not implemented");
  }
  catch(Exception e)
  {
    Console.WriteLine($"[{DateTime.Now:O}] {description} failed:");
    Console.WriteLine(e);
  }

  Console.WriteLine();
}