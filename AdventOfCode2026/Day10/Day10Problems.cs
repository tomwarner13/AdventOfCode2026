using System.Net;

namespace AdventOfCode2026.Day10;

using Util;

public class Day10Problems : Problems
{
  protected override int Day => 10;

  public override string Problem1(string[] input, bool isTestInput)
  {
    var map = new List<string>();
    var startingRobots = new List<GridPoint>();
    var result = 1L;
    var yPosition = 0;
    
    foreach (var line in input)
    {
      if (!string.IsNullOrWhiteSpace(line))
      {
        for(var x = 0; x < line.Length; x++)
          if(line[x] == '@') startingRobots.Add(new(x, yPosition));
        
        map.Add(line);
        yPosition++;
      }
      else
      {
        result *= CalculateAllRobotMoves([.. map], startingRobots);
        map.Clear();
        startingRobots.Clear();
        yPosition = 0;
      }
    }
    
    //handle that the last line may not be empty
    result *= CalculateAllRobotMoves([.. map], startingRobots);

    return result.ToString();
  }

  private static int CalculateAllRobotMoves(string[] map, List<GridPoint> startingRobots)
  {
    var totalMoves = 0;

    foreach (var robot in startingRobots)
    {
      var pointsByDistance = new Dictionary<GridPoint, int> 
      { 
        { new(robot.X, robot.Y), 0 }
      };

      var currentVisitingPoints = robot.GetCardinalNeighbors()
        .Where(n => !pointsByDistance.ContainsKey(n) && map[n.Y][n.X] != '#')
        .ToList();
      var currentDistance = 1;
      var shelterFound = false;
      
      while (!shelterFound && currentVisitingPoints.Count > 0)
      {
        var nextPointsToVisit = new List<GridPoint>();

        foreach (var point in currentVisitingPoints)
        {
          if (map[point.Y][point.X] == 'S')
          {
            totalMoves += currentDistance;
            shelterFound = true;
            break;
          }

          pointsByDistance[point] = currentDistance;
          nextPointsToVisit.AddRange(point.GetCardinalNeighbors()
            .Where(n => !pointsByDistance.ContainsKey(n) && map[n.Y][n.X] != '#'));
        }

        currentVisitingPoints = nextPointsToVisit;
        currentDistance++;
      }

      if(!shelterFound) throw new ThisShouldNeverHappenException("no route found");
    }

    return totalMoves;
  }

  public override string Problem2(string[] input, bool isTestInput)
  {    
    var map = new List<string>();
    var startingRobots = new List<GridPoint>();
    var shelters = new List<GridPoint>();
    var result = 1L;
    var yPosition = 0;
    
    foreach (var line in input)
    {
      if (!string.IsNullOrWhiteSpace(line))
      {
        for (var x = 0; x < line.Length; x++)
        {
          switch (line[x])
          {
            case '@':
              startingRobots.Add(new(x, yPosition));
              break;
            case 'S':
              shelters.Add(new(x, yPosition));
              break;
          }
        }

        map.Add(line);
        yPosition++;
      }
      else
      {
        var regionResult = CalculateBroadcastRobotMoves([.. map], startingRobots, shelters);
        
        D($"result found: {regionResult}", force: true);
        result *= regionResult;
        
        map.Clear();
        startingRobots.Clear();
        shelters.Clear();
        yPosition = 0;
      }
    }
    
    //handle that the last line may not be empty
    var finalRegionResult = CalculateBroadcastRobotMoves([.. map], startingRobots, shelters);
        
    D($"final region result found: {finalRegionResult}", force: true);
    result *= finalRegionResult;
    
    return result.ToString();
  }
  
  //taking dijkstra's algorithm..........to the Nth dimension
  private static int CalculateBroadcastRobotMoves(string[] map, List<GridPoint> startingRobots, List<GridPoint> shelters)
  {
    var totalInstructions = 1;
    var shelterKey = FlattenPositions(shelters);
    var statesByDistance = new Dictionary<string, int>
    {
      { FlattenPositions(startingRobots), 0 }
    };
    var currentStatesToVisit = 
      GetNextStates(startingRobots, statesByDistance, map).ToList();

    while (currentStatesToVisit.Count > 0)
    {
      var nextStatesToVisit = new List<List<GridPoint>>();

      foreach (var state in currentStatesToVisit)
      {
        var position = FlattenPositions(state);
        if (position == shelterKey) return totalInstructions;
        
        statesByDistance[FlattenPositions(state)] = totalInstructions;
        nextStatesToVisit.AddRange(GetNextStates(state, statesByDistance, map));
      }

      currentStatesToVisit = nextStatesToVisit;
      totalInstructions++;
    }

    throw new ThisShouldNeverHappenException("no valid sequence found");
  }

  private static IEnumerable<List<GridPoint>> GetNextStates(List<GridPoint> currentRobots,
    Dictionary<string, int> visitedStates, string[] map)
  {
    foreach (var possibleMove in GridPoint.CardinalDirections)
    {
      var possibleNextState = new List<GridPoint>();
      foreach (var robot in currentRobots)
      {
        var movedRobot = robot + possibleMove;
        if(map[movedRobot.Y][movedRobot.X] != '#')
          possibleNextState.Add(movedRobot);
        else
          possibleNextState.Add(robot);
      }

      if (!visitedStates.ContainsKey(FlattenPositions(possibleNextState))) yield return possibleNextState;
    }
  }

  private static string FlattenPositions(List<GridPoint> points)
    => string.Join('|', points.Select(p => p.ToString()));
  
  protected override string TestInput => """
                                         ###################
                                         #@#...#@....#@....#
                                         #.#.#.#.###.#.#####
                                         #...#.#.#.#.#.#...#
                                         #.#####.#.#.#.#.#.#
                                         #....S#...#S#...#S#
                                         ###################

                                         #########################
                                         #@..#.#@....#@..#.#@....#
                                         #.###.#.#####.#.#.#####.#
                                         #.....#.#...#.#.#.#.#...#
                                         #####.#.#.###.###.#.#.###
                                         #....S#....S#....S#....S#
                                         #########################

                                         #########################
                                         #@..#...#@....#.#@......#
                                         #.#.#.#.#.#####.#.#.#####
                                         #.#...#.#.#.....#.#.....#
                                         #.#######.#.###.#.#####.#
                                         #...#...#.#...#.#.#...#.#
                                         #.#.#.###.###.#.#.###.#.#
                                         #.#....S#.....#S#...#..S#
                                         #########################
                                         """;
}