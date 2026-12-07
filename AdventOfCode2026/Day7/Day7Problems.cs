namespace AdventOfCode2026.Day7;

using System.Text.RegularExpressions;
using Microsoft.Z3;
using Util;

public partial class Day7Problems : Problems
{
  protected override int Day => 7;

  public override string Problem1(string[] input, bool isTestInput)
  {
    var knownLocations = new Dictionary<string, GridPoint>();

    var unparsedInputs = 
      input.Where(line => !TryParseInput(line, ref knownLocations)).ToList();

    while (unparsedInputs.Count != 0)
    {
      List<string> nextUnparsedInputs =
      [
        .. unparsedInputs.ToArray().Where(line => !TryParseInput(line, ref knownLocations))
      ];

      if (knownLocations.TryGetValue("SHOVEL", out var shovelPos)) 
        return $"{shovelPos.X},{shovelPos.Y}";
      unparsedInputs = nextUnparsedInputs;
    }
    
    throw new ThisShouldNeverHappenException("no solution found");
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    using var ctx = new Context();
    var solver = ctx.MkSolver();
    var constraints = new Dictionary<string, Expr>();

    foreach (var line in input)
    {
      ParseToConstraints(line, ref constraints, ctx, ref solver);
    }

    D("checking...", force: true);
    if (solver.Check() != Status.SATISFIABLE)
    {
      return "unsatisfied";
    }
    D("checked...", force: true);
    
    var shovelx = ((RatNum)solver.Model.Evaluate(constraints["SHOVEL:X"])).ToDecimalString(2);
    var shovely = ((RatNum)solver.Model.Evaluate(constraints["SHOVEL:Y"])).ToDecimalString(2);
    D($"shovel:{shovelx},{shovely}", force: true);

    if (true || isTestInput)
    {
      foreach (var resolved in constraints)
      {
        if (resolved.Key.Contains(":X"))
        {
          var point = resolved.Key.Split(':')[0];
          var pointX = ((RatNum)solver.Model.Evaluate(constraints[$"{point}:X"])).ToDecimalString(2);
          var pointY = ((RatNum)solver.Model.Evaluate(constraints[$"{point}:Y"])).ToDecimalString(2);
          D($"{point}:{pointX},{pointY}", force: true);
        }
      }
    }

    var x = ((RatNum)solver.Model.Evaluate(constraints["X:X"])).ToDecimalString(2);
    var y = ((RatNum)solver.Model.Evaluate(constraints["X:Y"])).ToDecimalString(2);

    return $"{x},{y}";
  }

  public string Problem2Old(string[] input, bool isTestInput)
  {    
    var knownLocations = new Dictionary<string, GridPoint>();

    var unparsedInputs = 
      input.Where(line => !TryParseInput(line, ref knownLocations)).ToList();

    var locationsFound = true;
    while (unparsedInputs.Count != 0 && locationsFound)
    {
      List<string> nextUnparsedInputs =
      [
        .. unparsedInputs.ToArray().Where(line => !TryParseInput(line, ref knownLocations))
      ];

      if (unparsedInputs.Count == nextUnparsedInputs.Count) locationsFound = false;
      unparsedInputs = nextUnparsedInputs;
    }
    
    using var ctx = new Context();
    var solver = ctx.MkSolver();
    
    //set known points
    foreach (var knownLocation in knownLocations)
    {
      var locX = ctx.MkRealConst($"{knownLocation.Key}:X");
      var locY = ctx.MkRealConst($"{knownLocation.Key}:Y");
      solver.Add(ctx.MkEq(locX, ctx.MkReal(knownLocation.Value.X)));
      solver.Add(ctx.MkEq(locY, ctx.MkReal(knownLocation.Value.Y)));
    }
    
    //set equations for all unknowns
    foreach (var unparsed in unparsedInputs)
    {
      //add equations for each -- need to save expressions for X:X and X:Y!
    }

    // 559 before any improvements
    // 507 with back-parsing on From
    // 503 with flexible midpoint
    return $"unparsed: {unparsedInputs.Count}" + 
           Environment.NewLine + string.Join(Environment.NewLine, 
             unparsedInputs.Select(l => FindReferencedPoints(l, ref knownLocations)).ToArray());
    

    
    throw new ThisShouldNeverHappenException("no solution found");
  }
  
  private static void ParseToConstraints(string line, ref Dictionary<string, Expr> constraints, 
    Context ctx, ref Solver solver)
  {
    #region point
    var pointMatch = PointRegex().Match(line);
    if (pointMatch.Success)
    {
      var pointX = ctx.MkRealConst($"{pointMatch.Groups[1].Value}:X");
      var pointY = ctx.MkRealConst($"{pointMatch.Groups[1].Value}:Y");
      
      solver.Add(ctx.MkEq(pointX, ctx.MkReal(int.Parse(pointMatch.Groups[2].Value))));
      solver.Add(ctx.MkEq(pointY, ctx.MkReal(int.Parse(pointMatch.Groups[3].Value))));

      constraints[$"{pointMatch.Groups[1].Value}:X"] = pointX;
      constraints[$"{pointMatch.Groups[1].Value}:Y"] = pointY;
    }
    #endregion

    #region between
    var betweenMatch = BetweenRegex().Match(line);
    if (betweenMatch.Success)
    {
      var midPoint = betweenMatch.Groups[1].Value;
      var end1 = betweenMatch.Groups[2].Value;
      var end2 = betweenMatch.Groups[3].Value;
      
      var midPointX = ctx.MkRealConst($"{midPoint}:X");
      var midPointY = ctx.MkRealConst($"{midPoint}:Y");
      var end1X = ctx.MkRealConst($"{end1}:X");
      var end1Y = ctx.MkRealConst($"{end1}:Y");
      var end2X = ctx.MkRealConst($"{end2}:X");
      var end2Y = ctx.MkRealConst($"{end2}:Y");
      
      solver.Add(ctx.MkEq(midPointX, ctx.MkDiv(ctx.MkAdd(end1X, end2X), ctx.MkReal(2))));
      solver.Add(ctx.MkEq(midPointY, ctx.MkDiv(ctx.MkAdd(end1Y, end2Y), ctx.MkReal(2))));

      constraints[$"{midPoint}:X"] = midPointX;
      constraints[$"{midPoint}:Y"] = midPointY;
      constraints[$"{end1}:X"] = end1X;
      constraints[$"{end1}:Y"] = end1Y;
      constraints[$"{end2}:X"] = end2X;
      constraints[$"{end2}:Y"] = end2Y;
    }
    #endregion

    #region from
    var fromMatch = FromRegex().Match(line);
    if (fromMatch.Success)
    {
      var point1 = fromMatch.Groups[1].Value;
      var point2 = fromMatch.Groups[4].Value;
      
      var point1X = ctx.MkRealConst($"{point1}:X");
      var point1Y = ctx.MkRealConst($"{point1}:Y");
      var point2X = ctx.MkRealConst($"{point2}:X");
      var point2Y = ctx.MkRealConst($"{point2}:Y");
      
      solver.Add(ctx.MkEq(point2X, 
        ctx.MkSub(point1X, ctx.MkReal(int.Parse(fromMatch.Groups[2].Value)))));
      solver.Add(ctx.MkEq(point2Y, 
        ctx.MkSub(point1Y, ctx.MkReal(int.Parse(fromMatch.Groups[3].Value)))));

      constraints[$"{point1}:X"] = point1X;
      constraints[$"{point1}:Y"] = point1Y;
      constraints[$"{point2}:X"] = point2X;
      constraints[$"{point2}:Y"] = point2Y;
    }
    #endregion

    if (!betweenMatch.Success && !fromMatch.Success && !pointMatch.Success)
      throw new ThisShouldNeverHappenException($"unparsable line {line}");
  }

  private static bool TryParseInput(string line, ref Dictionary<string, GridPoint> knownLocations)
  {
    #region point
    var pointMatch = PointRegex().Match(line);
    if (pointMatch.Success)
    {
      knownLocations[pointMatch.Groups[1].Value] =
        new(int.Parse(pointMatch.Groups[2].Value), int.Parse(pointMatch.Groups[3].Value));
      return true;
    }
    #endregion

    #region between
    var betweenMatch = BetweenRegex().Match(line);
    if (betweenMatch.Success)
    {
      var midPoint = betweenMatch.Groups[1].Value;
      var end1 = betweenMatch.Groups[2].Value;
      var end2 = betweenMatch.Groups[3].Value;

      GridPoint? midPointPosition = null;
      if (knownLocations.TryGetValue(midPoint, out var midPointPos)) midPointPosition = midPointPos;
      
      GridPoint? endPoint1Position = null;
      if (knownLocations.TryGetValue(end1, out var endPoint1Pos)) endPoint1Position = endPoint1Pos;
            
      GridPoint? endPoint2Position = null;
      if (knownLocations.TryGetValue(end2, out var endPoint2Pos)) endPoint2Position = endPoint2Pos;
      
      if (endPoint1Position != null && endPoint2Position != null)
      {
        knownLocations[midPoint] =
          new((endPoint1Position.Value.X + endPoint2Position.Value.X) / 2,
            (endPoint1Position.Value.Y + endPoint2Position.Value.Y) / 2);
        return true;
      }

      if (endPoint1Position != null && midPointPosition != null)
      {
        knownLocations[end2] =
          new(midPointPosition.Value.X + (midPointPosition.Value.X - endPoint1Position.Value.X),
            midPointPosition.Value.Y + (midPointPosition.Value.Y - endPoint1Position.Value.Y));
        return true;
      }
      
      if (endPoint2Position != null && midPointPosition != null)
      {
        knownLocations[end1] =
          new(midPointPosition.Value.X + (midPointPosition.Value.X - endPoint2Position.Value.X),
            midPointPosition.Value.Y + (midPointPosition.Value.Y - endPoint2Position.Value.Y));
        return true;
      }
    }
    #endregion

    #region from
    var fromMatch = FromRegex().Match(line);
    if (fromMatch.Success)
    {
      var refPoint = fromMatch.Groups[4].Value;
      if (knownLocations.TryGetValue(refPoint, out var refPos))
      {
        knownLocations[fromMatch.Groups[1].Value] =
          new(refPos.X + int.Parse(fromMatch.Groups[2].Value), refPos.Y + int.Parse(fromMatch.Groups[3].Value));
        return true;
      }

      var firstRefPoint = fromMatch.Groups[1].Value;
      if (knownLocations.TryGetValue(firstRefPoint, out var firstRefPos))
      {
        knownLocations[refPoint] =
          new(firstRefPos.X - int.Parse(fromMatch.Groups[2].Value), firstRefPos.Y - int.Parse(fromMatch.Groups[3].Value));
        return true;
      }
    }
    #endregion
    
    return false;
  }

  private static string FindReferencedPoints(string line, ref Dictionary<string, GridPoint> knownLocations)
  {
    foreach (var word in StringUtils.ExtractWordsFromString(line))
    {
      if (knownLocations.TryGetValue(word, out var loc))
      {
        line += $"!!!!!!!!!!!! ref known !!!!!!!!!!!!! {word} | {loc}";
      }
    }

    return line;
  }
  
  private bool CheckIfX(GridPoint point, HashSet<GridPoint> allPoints)
  {
    const int xTolerance = 1;

    for (var searchSize = 0; searchSize < xTolerance; searchSize++)
    {
      if (!allPoints.Contains(new(point.X + searchSize, point.Y - searchSize)) ||
          !allPoints.Contains(new(point.X + searchSize, point.Y + searchSize)) ||
          !allPoints.Contains(new(point.X - searchSize, point.Y - searchSize)) ||
          !allPoints.Contains(new(point.X - searchSize, point.Y + searchSize)))
        return false;
    }

    return true;
  }
  
  protected override string TestInput => """
                                         A is at 10606,13707
                                         B is +17,-161 from A
                                         C is -91,+60 from D
                                         E is at 10379,13888
                                         G is +0,-0 from H
                                         SHOVEL is between F and C
                                         F is at 9960,13817
                                         D is between E and B
                                         """;
  
  
  [GeneratedRegex(@"(\w+) is at (\d+),(\d+)", RegexOptions.Compiled)]
  private static partial Regex PointRegex();
  
  [GeneratedRegex(@"(\w+) is between (\w+) and (\w+)", RegexOptions.Compiled)]
  private static partial Regex BetweenRegex();
  
  [GeneratedRegex(@"(\w+) is ([\+\-]\d+),([\+\-]\d+) from (\w+)", RegexOptions.Compiled)]
  private static partial Regex FromRegex();
}