using System.Text;

namespace AdventOfCode.Year2026.Days.DayFive
{
    public record ButtonCombo
    {
        public long Result { get; set; }

        public List<Button> ButtonsPressed { get; set; } = new();

        internal string Print()
        {
            StringBuilder printLine = new();
            printLine.Append(Result.ToString().PadRight(10, ' '));
            printLine.Append(": ");

            if (ButtonsPressed.Count == 0)
                printLine.Append("(no buttons pushed)");
            else
                ButtonsPressed.ForEach((b) =>
                {
                    printLine.Append(b.Text);
                });

            return printLine.ToString();
        }
    }
}
