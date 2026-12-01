namespace Tests.Day12Tests;

using AdventOfCode3000.Day12;
using AdventOfCode3000.Util;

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