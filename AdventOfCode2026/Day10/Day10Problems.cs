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
    throw new NotImplementedException();
  }
  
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