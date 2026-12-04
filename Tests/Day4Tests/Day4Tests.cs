namespace Tests.Day4Tests;

using AdventOfCode2026.Day4;

public class Day4Tests
{
  private Day4Problems _problems;
  
  [OneTimeSetUp]
  public void Setup()
  {
    _problems = new();
  }

  [TestCase("???????", 1)]
  [TestCase("???r???", 1)]
  [TestCase("rgb??????????", 3)]
  [TestCase("??bg?v??", 4)]
  [TestCase("o??v???y", 5)]
  [TestCase("?rv", 2)]
  [TestCase("rgbrgbrgbr", 3)]
  public void FindShortestMaskTests(string barcode, int expectedLength)
  {
    Assert.That(Day4Problems.FindShortestMask(barcode), Is.EqualTo(expectedLength));
  }
}