namespace Tests.Day2Tests;

using AdventOfCode3000.Day2;
using AdventOfCode3000.Util;

public class Day2Tests
{
  private Day2Problems _problems;
  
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