namespace AdventOfCode2026.Day4;

using Util;

public class Day4Problems : Problems
{
  protected override int Day => 4;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    return input.Sum(barcode => FindShortestMask(barcode)).ToString();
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
      if (testChar == maskChar) continue;
      
      if (maskChar == '?') mask[testPos % minMaskLength] = testChar;
      else return FindShortestMask(barcode, minMaskLength + 1);
    }

    return minMaskLength;
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    var bigBarcode = string.Concat(input);
    return FindShortestMask(bigBarcode).ToString();
  }
  
  protected override string TestInput => """
                                         rro??
                                         ?g
                                         ?g???
                                         ??r?????
                                         ??g?
                                         ??
                                         yy?v?o
                                         ???v
                                         b?g??
                                         ?y??v?or
                                         ????r?o
                                         ??
                                         ?????
                                         ?r??v?r
                                         """;
}