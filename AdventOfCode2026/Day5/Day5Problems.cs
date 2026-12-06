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
    var possibleValues = new HashSet<int> { 0 };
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
    var rawInstructions = input[0].Split(' ');
    var parsedInstructions = 
      rawInstructions.Select(MicrowaveInstruction.Parse).ToArray();
    var possibleValues = new HashSet<int>() { 0 };
    int[] iterValues;
    do
    {
      iterValues = [.. possibleValues];
      foreach (var value in iterValues)
      {
        foreach (var instruction in parsedInstructions)
        {
          var timeResult = instruction.Op(value);
          if (timeResult < 10000) possibleValues.Add(instruction.Op(value));
        }
      }
    } while (iterValues.Length != possibleValues.Count);
    
    return possibleValues.Sum().ToString();
  }
  
  protected override string TestInput => @"[9] [*9] [/2] [1->9] [oct] [bksp]";
}