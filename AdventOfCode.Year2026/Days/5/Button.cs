namespace AdventOfCode.Year2026.Days.DayFive;

public enum Operand
{
    Append,
    Multiply,
    Divide,
    Replace,
    Octal,
    Backspace
}

public record Button
{
    public Button(string text)
    {
        this.Text = text;

        if (text.Equals("[oct]"))
            this.Operand = Operand.Octal;
        else if (text.Equals("[bksp]"))
            this.Operand = Operand.Backspace;
        else if (text.Contains("->"))
        {
            this.Operand = Operand.Replace;
            var numbers = text.Substring(1, text.Length - 2).Split(("->".ToCharArray()), StringSplitOptions.RemoveEmptyEntries);
            this.Value = int.Parse(numbers.First());
            this.Substitute = int.Parse(numbers.Last());
        }
        else if (text.StartsWith("[/"))
        {
            this.Operand = Operand.Divide;
            this.Value = int.Parse(text.Substring(2, text.Length - 3));
        }
        else if (text.StartsWith("[*"))
        {
            this.Operand = Operand.Multiply;
            this.Value = int.Parse(text.Substring(2, text.Length - 3));
        }
        else
        {
            this.Operand = Operand.Append;
            this.Value = int.Parse(text.Substring(1, text.Length - 2));
        }
    }
    
    public string Text { get; set; }
    public int? Value { get; set; }
    public int? Substitute { get; set; }
    public Operand Operand { get; set; }
}