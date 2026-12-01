namespace Tests.Day12Tests;

using AdventOfCode2026.Day12;
using AdventOfCode2026.Util;

public class Day12Tests
{
  private Day12Problems _problems;
  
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