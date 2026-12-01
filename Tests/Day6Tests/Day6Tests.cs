namespace Tests.Day6Tests;

using AdventOfCode3000.Day6;
using AdventOfCode3000.Util;

public class Day6Tests
{
  private Day6Problems _problems;
  
  [OneTimeSetUp]
  public void Setup()
  {
    _problems = new();
  }
  
  [Test]
  public void IsProblemClass()
  {
    Assert.That(_problems, Is.AssignableTo<Problems>());
  }
}