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
    var trees = new HashSet<GridPoint>();
    var foundSquares = 0;
    var xBound = input[0].Length;
    var yBound = input.Length;
    for(var x = 0; x < xBound; x++)
      for(var y = 0; y < yBound; y++)
        if(input[y][x] == '#') trees.Add(new GridPoint(x, y));

    foreach (var tree in trees)
    {
      for (var squareSize = 1; squareSize < xBound; squareSize++)
      {
        for (var rotation = 0; 
             rotation < squareSize 
               && rotation <= tree.X //exclude most egregious invalid cases from checking
               && tree.Y + rotation <= input.Length
               && tree.Y + squareSize <= input.Length;
             rotation++)
        {
          //skip just this case because rotating farther might fit again
          if (tree.X + squareSize - rotation >= xBound) continue; 
          
          Dbe(() => $"checking tree {tree} with square size {squareSize} at rotation {rotation}");
          var pointsChecked = new List<GridPoint>
          {
            new (tree.X + squareSize - rotation, tree.Y + rotation), //top right, -1+1
            new (tree.X - rotation, tree.Y + squareSize - rotation), //bot left, -1-1
            new (tree.X + squareSize - (2 * rotation), tree.Y + squareSize) //bot right, -2+0
          };

          var isMatch = true;
          foreach (var checkPoint in pointsChecked)
          {
            Dbe(() => $"checking point {checkPoint}");
            if (trees.Contains(checkPoint))
            {
              D("match");
            }
            else
            {
              D("no match");
              isMatch = false;
              break;
            }
          }
          
          if(isMatch)
          {
            D("square found");
            foundSquares++; 
          }
        }
      }
    }

    return foundSquares.ToString();
  }
  
  protected override string TestInput => """
                                         #..#..#
                                         .......
                                         .......
                                         #..#..#
                                         .......
                                         .......
                                         #..#..#
                                         """;
}