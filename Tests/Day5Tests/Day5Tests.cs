namespace Tests.Day5Tests;

using AdventOfCode3000.Day5;
using AdventOfCode3000.Util;

public class Day5Tests
{
  private Day5Problems _problems;
  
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