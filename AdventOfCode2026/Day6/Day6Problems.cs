namespace AdventOfCode2026.Day6;

using System.Text.Json.Serialization;
using Util;

public class Day6Problems : Problems
{
  protected override int Day => 6;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    if (isTestInput)
    {
      input = ImprovedTestInput.Split('\n');
    }
    
    var idsByConnections = new Dictionary<int, HashSet<int>>();

    foreach (var line in input)
    {
      var lineIds = StringUtils.ExtractIntsFromString(line).ToArray();
      if (!idsByConnections.TryAdd(lineIds[0], [.. lineIds[1..]]))
      {
        idsByConnections[lineIds[0]].UnionWith(lineIds[1..]);
      }

      foreach (var light in lineIds[1..])
      {
        if (!idsByConnections.TryAdd(light, [lineIds[0]]))
          idsByConnections[light].Add(lineIds[0]);
      }
    }
    
    var currentLight = idsByConnections.OrderBy(kvp => kvp.Value.Count)
      .ThenBy(kvp => kvp.Key)
      .First();
    
    var orderedLights = new List<int>();
    var visitedLights = new HashSet<int>();
    var endOfRowMarker = 2;
    var rowLength = 0;
    var interestingLights = new Dictionary<int, GridPoint>()
    {
      { 1, new() },
      { 2, new() },
      { 3, new() },
      { 19, new() },
      { 23, new() },
      { 25, new() },
      { 2026, new() }
    };

    while (orderedLights.Count < idsByConnections.Count)
    {
      orderedLights.Add(currentLight.Key);
      visitedLights.Add(currentLight.Key);

      if (interestingLights.ContainsKey(currentLight.Key))
      {
        var knownRowLength = isTestInput ? 5 : 41;
        //handle the fact that this algorithm builds the grid by "stripes" of alternating directions, so odd rows are built backward
        var yCoord = (orderedLights.Count - 1) / knownRowLength;
        var isOddRow = yCoord % 2 == 1;
        var xCoord = isOddRow ? 
          knownRowLength - ((orderedLights.Count - 1) % knownRowLength) :
          (orderedLights.Count - 1) % knownRowLength;
        
        interestingLights[currentLight.Key] = 
          new(xCoord, yCoord);
      }

      //make things a bit more deterministic, by choosing the lowest ID'd light if there's ambiguity (on the first iteration)
      var connectedLights = currentLight.Value
        .Where(l => !visitedLights.Contains(l)).Order().ToArray();

      if (connectedLights.Length == 1)
      {
        if(rowLength == 0) rowLength = orderedLights.Count;
        endOfRowMarker = 0;
      }
      var bestConnection = -1;

      if (endOfRowMarker == 2)
      {
        var leastConnections = 5;
        foreach (var light in connectedLights)
        {
          var activeConnections = idsByConnections[light].Count(l => !visitedLights.Contains(l));
          if (activeConnections >= leastConnections) continue;
          leastConnections = activeConnections;
          bestConnection = light;
        }
      }
      else
      {
        var mostConnections = -1;
        foreach (var light in connectedLights)
        {
          var activeConnections = idsByConnections[light].Count;
          if (activeConnections <= mostConnections) continue;
          mostConnections = activeConnections;
          bestConnection = light;
        }
        
        endOfRowMarker++;
      }

      if(bestConnection > -1) currentLight = new(bestConnection, idsByConnections[bestConnection]);
    }

    D($"row length: {rowLength}, total lights: {orderedLights.Count}, calculated row length: {Math.Sqrt(orderedLights.Count)}", force: true);
    foreach (var light in interestingLights)
    {
      D($"{light.Key} | {light.Value}", force: true);
    }
    return orderedLights[orderedLights.Count / 2].ToString();
  }

  
  public override string Problem2(string[] input, bool isTestInput)
  {
    #region parse input and assign IDs to raw coords
    var idsByConnections = new Dictionary<int, HashSet<int>>();

    foreach (var line in input)
    {
      var lineIds = StringUtils.ExtractIntsFromString(line).ToArray();
      if (!idsByConnections.TryAdd(lineIds[0], [.. lineIds[1..]]))
      {
        idsByConnections[lineIds[0]].UnionWith(lineIds[1..]);
      }

      foreach (var light in lineIds[1..])
      {
        if (!idsByConnections.TryAdd(light, [lineIds[0]]))
          idsByConnections[light].Add(lineIds[0]);
      }
    }
    
    var currentLight = idsByConnections.OrderBy(kvp => kvp.Value.Count)
      .ThenByDescending(kvp => kvp.Key).First();
    
    var orderedLights = new List<int>();
    var visitedLights = new HashSet<int>();
    var endOfRowMarker = 2;
    var rowLength = 0;
    var interestingLights = new Dictionary<int, GridPoint>()
    {
      { 1, new() },
      { 2, new() },
      { 3, new() },
      { 4, new() },
      { 5, new() },
      { 6, new() },
      { 7, new() },
      { 8, new() },
      { 9, new() },
      { 2026, new() }
    };

    while (orderedLights.Count < idsByConnections.Count)
    {
      orderedLights.Add(currentLight.Key);
      visitedLights.Add(currentLight.Key);

      var knownRowLength = isTestInput ? 3 : 41; //warning hardcoded
      //handle the fact that this algorithm builds the grid by "stripes" of alternating directions, so odd rows are built backward
      var yCoord = (orderedLights.Count - 1) / knownRowLength;
      var isOddRow = yCoord % 2 == 1;
      var xCoord = isOddRow ? 
        knownRowLength - ((orderedLights.Count - 1) % knownRowLength) :
        orderedLights.Count % knownRowLength;

      if (xCoord < 0 || xCoord >= knownRowLength || yCoord < 0 || yCoord >= knownRowLength)
      {
        D($"detected out-of-bounds point {currentLight.Key} : {xCoord},{yCoord}", force: true);
      }
      
      if (interestingLights.ContainsKey(currentLight.Key))
      {
        interestingLights[currentLight.Key] = 
          new(xCoord, yCoord);
      }

      //make things a bit more deterministic, by choosing the lowest ID'd light if there's ambiguity (on the first iteration)
      var connectedLights = currentLight.Value
        .Where(l => !visitedLights.Contains(l)).Order().ToArray();

      if (connectedLights.Length == 1)
      {
        if(rowLength == 0) rowLength = orderedLights.Count;
        endOfRowMarker = 0;
      }
      var bestConnection = -1;

      if (endOfRowMarker == 2)
      {
        var leastConnections = 5;
        foreach (var light in connectedLights)
        {
          var activeConnections = idsByConnections[light].Count(l => !visitedLights.Contains(l));
          if (activeConnections >= leastConnections) continue;
          leastConnections = activeConnections;
          bestConnection = light;
        }
      }
      else
      {
        var mostConnections = -1;
        foreach (var light in connectedLights)
        {
          var activeConnections = idsByConnections[light].Count;
          if (activeConnections <= mostConnections) continue;
          mostConnections = activeConnections;
          bestConnection = light;
        }
        
        endOfRowMarker++;
      }

      if(bestConnection > -1) currentLight = new(bestConnection, idsByConnections[bestConnection]);
    }

    D($"row length: {rowLength}, total lights: {orderedLights.Count}, calculated row length: {Math.Sqrt(orderedLights.Count)}", force: true);
    foreach (var light in interestingLights)
    {
      D($"{light.Key} | {light.Value}", force: true);
    }
    
    #endregion

    var foundP1 = interestingLights[1];
    var foundP2 = interestingLights[2];
    var foundP3 = interestingLights[3];

    GridPoint expectedP1, expectedP2, expectedP3, foundGoalPoint;

    if (isTestInput)
    {
      expectedP1 = new(11, 20);
      expectedP2 = new(10, 22);
      expectedP3 = new(12, 20);
      foundGoalPoint = interestingLights[7];
    }
    else
    {
      expectedP1 = new(47, 30);
      expectedP2 = new(29, 59);
      expectedP3 = new(56, 35);
      foundGoalPoint = interestingLights[2026];
    }
    
    var foundP1toP2 = GridPoint.MeasureLinearDistance(foundP1, foundP2);
    var foundP2toP3 = GridPoint.MeasureLinearDistance(foundP2, foundP3);
    var foundP3toP1 = GridPoint.MeasureLinearDistance(foundP3, foundP1);
    
    var expectedP1toP2 = GridPoint.MeasureLinearDistance(expectedP1, expectedP2);
    var expectedP2toP3 = GridPoint.MeasureLinearDistance(expectedP2, expectedP3);
    var expectedP3toP1 = GridPoint.MeasureLinearDistance(expectedP3, expectedP1);

    D($"1 -> 2: actual: {foundP1toP2:2} | expected: {expectedP1toP2:2}", force: true);
    D($"2 -> 3: actual: {foundP2toP3:2} | expected: {expectedP2toP3:2}", force: true);
    D($"3 -> 1: actual: {foundP3toP1:2} | expected: {expectedP3toP1:2}", force: true);

    var workingP1 = foundP1 - foundP2;
    var workingP2 = foundP2 - foundP2; //should be zero lol but good sanity check
    var workingP3 = foundP3 - foundP2;
    var workingGoalPoint = foundGoalPoint - foundP2;

    var translatedExpectedP1 = expectedP1 - expectedP2;
    var translatedExpectedP3 = expectedP3 - expectedP2;
    
    //rotate until P1 and P3 are in the lower right quadrant (like on expected shape)
    var rotationsAttempted = 0;
    var flipsAttempted = 0;
    while (!(workingP1.X > 0 && workingP1.Y < 0 && workingP3.X > 0 && workingP3.Y < 0))
    {
      if (rotationsAttempted > 4) throw new ThisShouldNeverHappenException("too many rotations");

      workingP1 = new(workingP1.Y * -1, workingP1.X);
      workingP3 = new(workingP3.Y * -1, workingP3.X);
      workingGoalPoint = new(workingGoalPoint.Y * -1, workingGoalPoint.X);

      rotationsAttempted++;
    }

    //this throws but appears to be because we are perhaps off by one on finding the original P3, need to debug that
    while(workingP1 != translatedExpectedP1 || workingP3 != translatedExpectedP3)
    {
      if(flipsAttempted > 1) throw new ThisShouldNeverHappenException("too many flips");

      workingP1 = new(workingP1.Y * -1, workingP1.X * -1);
      workingP3 = new(workingP3.Y * -1, workingP3.X * -1);
      workingGoalPoint = new(workingGoalPoint.Y * -1, workingGoalPoint.X * -1);
      
      flipsAttempted++;
    }
    
    //now translate everything up to the expected shape, by adding expectedP2
    workingP1 += expectedP2;
    workingP2 += expectedP2; //this had better be expectedP2 lol
    workingP3 += expectedP2;
    workingGoalPoint += expectedP2;

    if (workingP1 != expectedP1)
      throw new ThisShouldNeverHappenException($"p1 mismatch {workingP1} | {expectedP1}");
    
    if (workingP2 != expectedP2)
      throw new ThisShouldNeverHappenException($"p2 mismatch {workingP2} | {expectedP2}");
    
    if (workingP3 != expectedP3)
      throw new ThisShouldNeverHappenException($"p1 mismatch {workingP3} | {expectedP3}");

    return $"{workingGoalPoint.X},{workingGoalPoint.Y}";
  }

  //more useful troubleshooting input, 5x5 in ascending order
  private static string ImprovedTestInput => """
                                             1-2,6
                                             2-7,3
                                             3-8,4
                                             4-9,5
                                             5-10
                                             6-11,7
                                             7-8,12
                                             8-9,13
                                             9-14,10
                                             10-15
                                             11-16,12
                                             12-17,13
                                             13-18,14
                                             14-19,15
                                             15-20
                                             16-17,21
                                             17-18,22
                                             18-19,23
                                             19-24,20
                                             20-25
                                             21-22
                                             22-23
                                             23-24
                                             24-25
                                             """;

  protected override string TestInput => """
                                         7-8
                                         6-9,8
                                         1-4,6
                                         5-7,6,2
                                         9-2,4
                                         3-1
                                         8-3
                                         """;
}