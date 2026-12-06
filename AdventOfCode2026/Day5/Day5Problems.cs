namespace AdventOfCode2026.Day5;

using Util;

public class Day5Problems : Problems
{
  protected override int Day => 5;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var rawInstructions = input[0].Split(' ');
    var parsedInstructions = 
      rawInstructions.Select(MicrowaveInstruction.Parse).ToArray();
    var possibleValues = new HashSet<int>() { 0 };
    for (var i = 0; i < 3; i++)
    {
      var iterValues = possibleValues.ToArray();
      foreach (var value in iterValues)
      {
        foreach (var instruction in parsedInstructions)
        {
          possibleValues.Add(instruction.Op(value));
        }
      }
    }
    
    return possibleValues.Sum().ToString();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }
  
  
  
  protected override string TestInput => @"[9] [*9] [/2] [1->9] [oct] [bksp]";
}