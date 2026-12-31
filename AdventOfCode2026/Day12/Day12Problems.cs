namespace AdventOfCode2026.Day12;

using Util;

public class Day12Problems : Problems
{
  protected override int Day => 12;

  public override string Problem1(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }

  public class RoomDef
  {
    public readonly RecursiveRoom Recursive;
    public readonly MundaneRoom Mundane;

    public RoomDef(string[] rawMaps)
    {
      throw new NotImplementedException();
    }
  }

  public abstract class Room
  {
    
  }

  public class RecursiveRoom : Room
  {

    public RecursiveRoom(string[] map)
    {
      
    }
  }

  public class MundaneRoom : Room
  {
    
    public MundaneRoom(string[] map)
    {
      
    }
  }
  
  protected override string TestInput => """
                                         Room "T":

                                         92tt9
                                         2929t
                                         TTt2T
                                         ttt29
                                         99t9t

                                         ##.##
                                         ##..#
                                         ..#..
                                         #...#
                                         ##.##


                                         Room "t":

                                         t9tt9
                                         9t2tt
                                         t9t9t
                                         tt22t
                                         9tt29

                                         ##.##
                                         ##..#
                                         ..#..
                                         #..##
                                         ##.##


                                         Room "9":

                                         92229
                                         ttt9t
                                         t2ttt
                                         t9t29
                                         9tt9t

                                         ##.##
                                         ###.#
                                         ..#..
                                         #.###
                                         ##.##


                                         Room "2":

                                         92299
                                         222t2
                                         222t2
                                         9t222
                                         29229

                                         ##.##
                                         #..##
                                         ..#..
                                         ##..#
                                         ##.##
                                         """;
}