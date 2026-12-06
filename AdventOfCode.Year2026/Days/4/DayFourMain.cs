using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DayFour;

public class DayFourMain() : AdventOfCodeDay(Day.Four, false)
{

    public override async Task Run()
    {
        var linesOfInput = await LoadFile();

        List<Crate> barcodes = [];
        foreach (var crate in linesOfInput.Select(line => new Crate
                 {
                     Barcode = line,
                 })
        )
        {
            crate.PrintingInstruction = CalculateInstruction(crate);
            barcodes.Add(crate);
        }
        SetResult1(barcodes.Sum(b => b.InstructionLength));

        var bigCrate = new Crate
        {
            Barcode = string.Concat(linesOfInput)
        };
        bigCrate.PrintingInstruction = CalculateInstruction(bigCrate);
        SetResult2(bigCrate.InstructionLength);

        await base.Run();
    }

    private string CalculateInstruction(Crate crate)
    {
        if (string.IsNullOrWhiteSpace(crate.Barcode))
            throw new ArgumentException("Barcode cannot be empty");

        var instructionLength = 1;
        while (true)
        {
            //If the value isn't divisible by our length, pad it out with some '?'
            var barcode = crate.Barcode;
            for (var padding = 0; padding < barcode.Length % instructionLength; padding++)
                barcode = barcode + '?';

            //Separate barcode into instruction chunks
            var chunks = barcode.Chunk(instructionLength).ToList();

            //The verticality of the chunks should be the same so transpose them together
            var transposed = Enumerable.Range(0, instructionLength)
                .Select(col => chunks.Select(row => row[col]).ToList())
                .ToList();

            // all the chars in each column should be either '?' or the same.
            if (transposed.All(colour => colour.Where(c => c != '?').Distinct().Count() <= 1))
            {
                var instruction = new string(transposed.Select(colour => colour.Where(c => c != '?').FirstOrDefault('?')).ToArray());

                WriteLine($"{crate.Barcode,-10} -> {chunks.Count} x [{instruction.Length}] {instruction}");

                return instruction;
            }
            else if (++instructionLength > crate.Barcode.Length)
            {
                throw new IndexOutOfRangeException("The instruction length is longer than the barcode");
            }
        }
    }
}
