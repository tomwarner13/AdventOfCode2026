namespace Tests.Day5Tests;

using AdventOfCode2026.Day5;
using AdventOfCode2026.Util;

public class Day5Tests
{
  private Day5Problems _problems;
  
  [OneTimeSetUp]
  public void Setup()
  {
    _problems = new();
  }

  //[9] [*9] [/2] [1->9] [oct] [bksp]
  [TestCase("9", "Append: 9")]
  [TestCase("[*9]", "Mult: 9")]
  [TestCase("/2", "Div: 2")]
  [TestCase("1->2", "Repl: 1 -> 2")]
  [TestCase("[oct]", "Oct")]
  [TestCase("[bksp]", "Bksp")]
  public void InstructionParses(string rawInstruction, string expectedResult)
  {
    var parsedInstr = MicrowaveInstruction.Parse(rawInstruction);
    Assert.That(parsedInstr.ToString(), Is.EqualTo(expectedResult));
  }
}