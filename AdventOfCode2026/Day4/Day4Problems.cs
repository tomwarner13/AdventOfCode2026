namespace AdventOfCode2026.Day4;

using Util;

public class Day4Problems : Problems
{
  protected override int Day => 4;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var totalRequiredInstructions = 0;
    foreach (var barcode in input)
    {
      totalRequiredInstructions += FindShortestMask(barcode);
    }

    return totalRequiredInstructions.ToString();
  }

  public static int FindShortestMask(string barcode, int minMaskLength = 1)
  {
    if(minMaskLength == barcode.Length)
      return barcode.Length;
    
    var mask = barcode[..minMaskLength].ToCharArray();

    for (var testPos = minMaskLength; testPos < barcode.Length; testPos++)
    {
      var testChar = barcode[testPos];
      if(testChar == '?') continue;
      var maskChar = mask[testPos % minMaskLength];
      if (testChar != maskChar)
      {
        if (maskChar == '?') mask[testPos % minMaskLength] = testChar;
        else return FindShortestMask(barcode, minMaskLength + 1);
      }
    }

    return minMaskLength;
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }
  
  protected override string TestInput => @"rgbrgbrgbr";
}