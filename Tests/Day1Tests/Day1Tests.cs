namespace Tests.Day1Tests;

using AdventOfCode2026.Day1;
using AdventOfCode2026.Util;

public class Day1Tests
{
  private Day1Problems _problems;
  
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