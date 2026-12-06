namespace AdventOfCode2026.Day5;

public abstract class MicrowaveInstruction
{
  public abstract int Op(int input);

  public static MicrowaveInstruction Parse(string raw)
  {
    raw = raw.Replace("[", "").Replace("]", "");

    if (raw.Length > 1 && raw[1] == '-')
      return new Replace(int.Parse($"{raw[0]}"), int.Parse($"{raw[3]}"));
    
    return raw switch
    {
      "oct" => new Octal(),
      "bksp" => new Backspace(),
      _ => raw[0] switch
      {
        '*' => new Multiply(int.Parse($"{raw[1]}")),
        '/' => new Divide(int.Parse($"{raw[1]}")),
        _ => new Append(int.Parse(raw))
      }
    };
  }
}

public class Append(int digit) : MicrowaveInstruction
{
  public override int Op(int input)
    => (input * 10) + digit;

  public override string ToString() => $"Append: {digit}";
}

public class Multiply(int digit) : MicrowaveInstruction
{
  public override int Op(int input)
    => input * digit;

  public override string ToString() => $"Mult: {digit}";
}

public class Divide(int digit) : MicrowaveInstruction
{
  public override int Op(int input)
    => input / digit;

  public override string ToString() => $"Div: {digit}";
}

public class Replace(int find, int replace) : MicrowaveInstruction
{
  private char Find => find.ToString()[0];
  private char Repl => replace.ToString()[0];

  public override int Op(int input)
    => int.Parse(input.ToString().Replace(Find, Repl));

  public override string ToString() => $"Repl: {Find} -> {Repl}";
}

public class Octal : MicrowaveInstruction
{
  public override int Op(int input)
    => int.Parse(Convert.ToString(input, 8));

  public override string ToString() => "Oct";
}

public class Backspace : MicrowaveInstruction
{
  public override int Op(int input)
    => input / 10;

  public override string ToString() => "Bksp";
}

/*

[A]: When pressed, appends A to the displayed value. (If the displayed value was 0, it is replaced with A instead.) So, if the screen currently shows 0, pushing [3] once would change the value to 3, and pushing it a second time would change the value to 33.
[*A]: When pressed, multiplies the displayed value by A. If the screen currently shows 0, pushing [*11] once would leave the value as 0; if the screen currently shows 123, pushing [*11] would change the value to 1353.
[/A]: When pressed, divides the displayed value by A, rounded down. If the screen currently shows 118, pushing [/7] would change the value to 16; pushing [/7] again would change the value to 2.
[A->B]: When pressed, replaces all instances of A in the displayed value with B. If the screen currently shows 101, pushing [1->8] would change the value to 808. If the screen currently shows 0, pushing [0->8] would change the value to 8.
[oct]: When pressed, replaces the displayed value with the digits of its octal representation. If the screen currently shows 123, pushing [oct] would change the value to 173; pushing [oct] a second time would change the value to 255.
[bksp]: When pressed, removes the rightmost digit of the displayed value. (If the displayed value only had one digit, the value becomes 0 instead.) If the screen currently shows 26, pushing [bksp] would change the value to 2; pushing [bksp] a second time would change the value to 0, and pushing [bksp] again would leave the value as 0.

*/