namespace Tests.Day7Tests;

using AdventOfCode3000.Day7;
using AdventOfCode3000.Util;

public class Day7Tests
{
  private Day7Problems _problems;
  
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