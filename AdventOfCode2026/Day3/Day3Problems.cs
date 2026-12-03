namespace AdventOfCode2026.Day3;

using Util;

public class Day3Problems : Problems
{
  protected override int Day => 3;

  public override string Problem1(string[] input, bool isTestInput)
  {
    var trees = new HashSet<GridPoint>();
    var foundSquares = 0;
    var xBound = input[0].Length;
    var yBound = input.Length;
    var bounds = new GridPoint(xBound, yBound);
    for(var x = 0; x < xBound; x++)
      for(var y = 0; y < yBound; y++)
        if(input[y][x] == '#') trees.Add(new GridPoint(x, y));

    foreach (var tree in trees)
    {
      for (var squareSize = 1;
           (tree + new GridPoint(squareSize, squareSize)).IsInBounds(bounds);
           squareSize++)
      {
        D($"checking tree {tree} with square size {squareSize}");
        if (!trees.Contains(new GridPoint(tree.X + squareSize, tree.Y))
            || !trees.Contains(new GridPoint(tree.X, tree.Y + squareSize))
            || !trees.Contains(new GridPoint(tree.X + squareSize, tree.Y + squareSize))) continue;
        D("square found");
        foundSquares++;
      }
    }

    return foundSquares.ToString();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }
  
  protected override string TestInput => """
                                         #.#.#
                                         .....
                                         #.#.#
                                         .....
                                         #.#.#
                                         """;
}