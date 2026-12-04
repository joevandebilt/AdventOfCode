namespace AdventOfCode.Year2026.Days.DayFour
{
    public record Crate
    {
        public string Barcode { get; set; } = null!;
        public string? PrintingInstruction { get; set; }
        public int InstructionLength => PrintingInstruction?.Length ?? 0;
    }
}
