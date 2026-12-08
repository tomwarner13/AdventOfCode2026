namespace AdventOfCode2026.Day8;

using Util;

public class Day8Problems : Problems
{
  protected override int Day => 8;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var seed = StringUtils.ExtractWordsFromString(input[0]).Last();
    var passwordStart = StringUtils.ExtractIntsFromString(input[1]).First();
    var passwordLength = StringUtils.ExtractIntsFromString(input[2]).First();

    var generatedString = seed;
    var step = 0;
    while (generatedString.Length < passwordStart + passwordLength)
    {
      var append = generatedString[step .. ((2 * step) + 1)].ToCharArray();
      Array.Reverse(append);
      generatedString += new string(append);
      step++;
    }

    return generatedString[(passwordStart - 1) .. (passwordStart + passwordLength - 1)];
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }
  
  protected override string TestInput => """
                                         Seed: abcde
                                         Password start: 60
                                         Password length: 8
                                         """;
}