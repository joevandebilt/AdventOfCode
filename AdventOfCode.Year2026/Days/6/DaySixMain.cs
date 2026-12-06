using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DaySix;

public class DaySixMain : AdventOfCodeDay
{
    private const bool _debugging = true;
    public DaySixMain() : base(Day.Six, _debugging) { }

    List<Light> lights = new();

    public override async Task Run()
    {
        var linesOfInput = await LoadFile();
        Dictionary<int, Light> lightConnections = new();

        foreach (var line in linesOfInput)
        {
            var parts = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
            var id = int.Parse(parts.First());
            var connections = parts.Last().Split(',').Select(c => int.Parse(c));
            foreach (var connection in connections)
            {
                if (lightConnections.ContainsKey(id))
                    lightConnections[id].Connections.Add(connection);
                else
                    lightConnections.Add(id, new Light { Id = id, Connections = [connection] });

                if (lightConnections.ContainsKey(connection))
                    lightConnections[connection].Connections.Add(id);
                else
                    lightConnections.Add(connection, new Light { Id = connection, Connections = [id] });
            }
        }

        lights = lightConnections.Select(l => l.Value).ToList();

        MapGrid();
        PrintLights();

        var maxRow = lights.Max(l => l.Row);
        var maxCol = lights.Max(l => l.Column);

        var midRow = maxRow / 2;
        var midCol = maxCol / 2;

        var midpoint = lights.Single(l => l.Row == midRow && l.Column == midCol);

        SetResult1(midpoint.Id);

        //Rotate + Flip + Shift Grid
        int flips = 0;
        int rotations = 0;
        ShiftAboutTarget(1, 47, 30);
        while (!OrientationValid())
        {
            RotateGridClockwise();
            rotations++;

            if (rotations == 4 && flips == 0)
            {
                FlipVertical();
                rotations = 0;
                flips++;
            }
            else if (rotations==4 && flips == 1)
            {
                //End of the line hombre
                throw new IndexOutOfRangeException("What the fuck do I do with this grid?");
            }

            ShiftAboutTarget(1, 47, 30);            
        }
        WriteLine($"Found after flipping grid {flips} times and rotating {rotations} times");

        var point = lights.Single(l => l.Id == 2026);
        SetResult2($"{point.Row},{point.Column}");

        await base.Run();
    }

    private void MapGrid()
    {
        //Start a corner and work your way outward along edge pieces that have 3 connections
        var corners = lights.Where(l => l.Connections.Count == 2).ToList();
        var edges = lights.Where(l => l.Connections.Count == 3).ToList();

        var currentLight = corners.First();
        currentLight.Mapped = true;

        var direction = Direction.Right;
        Light nextLight = null!;
        while (corners.Any(c => !c.Mapped) || edges.Any(e => !e.Mapped))
        {
            bool hitCorner = false;

            var possibleCorners = corners.Where(e => currentLight.Connections.Contains(e.Id) && !e.Mapped);
            var possibleEdges = edges.Where(e => currentLight.Connections.Contains(e.Id) && !e.Mapped);
            if (possibleCorners.Any())
            {
                nextLight = possibleCorners.Single();
                hitCorner = true;
            }
            else if (possibleEdges.Any())
            {
                nextLight = possibleEdges.First();
            }
            else
            {
                throw new Exception("Can't map edges");
            }

            nextLight.Column = currentLight.Column;
            nextLight.Row = currentLight.Row;
            nextLight.MoveDirection(direction);

            if (hitCorner)
                direction = direction.RotateClockwise();

            nextLight.Mapped = true;
            currentLight = nextLight;
        }

        int maxRow = corners.Max(c => c.Row);
        int maxCol = corners.Max(c => c.Column);

        for (int row = 1; row < maxRow; row++)
        {
            for (int col = 1; col < maxCol; col++)
            {
                //We are working left to right, so we should always know the light above and to the left
                var above = lights.First(l => l.Row == row - 1 && l.Column == col && l.Mapped);
                var left = lights.First(l => l.Row == row && l.Column == col-1 && l.Mapped);

                var lightAtThisPos = lights.Single(l => !l.Mapped && l.Connections.Count == 4 && l.Connections.Contains(above.Id) && l.Connections.Contains(left.Id));

                lightAtThisPos.Column = col;
                lightAtThisPos.Row = row;
                lightAtThisPos.Mapped = true;
            }
        }
    }

    private void RotateGridClockwise()
    {
        int rowCount = lights.Max(l => l.Row);
        foreach(var light in lights)
        {
            (light.Row, light.Column) = (light.Column, rowCount - 1 - light.Row);
        }
    }

    public void FlipVertical()
    {
        int rowCount = lights.Max(l => l.Row);
        foreach (var light in lights)
        {
            light.Row = rowCount - 1 - light.Row;
        }
    }

    private void ShiftAboutTarget(int id, int row, int col)
    {
        var targetCell = lights.Single(l => l.Id == id);
        var rowShift = row - targetCell.Row;
        var colShift = col - targetCell.Column;

        foreach(var light in lights)
        {
            light.Row = light.Row + rowShift;
            light.Column = light.Column + colShift;
        }
    }

    private bool OrientationValid()
    {
        var firstCell = lights.Single(l => l.Id == 1);
        if (firstCell.Row != 47 || firstCell.Column != 30)
            return false; 

        var secondCell = lights.Single(l => l.Id == 2);
        if (secondCell.Row != 29 || secondCell.Column != 59)
            return false;

        var thirdCell = lights.Single(l => l.Id == 3);
        if (thirdCell.Row != 56 || thirdCell.Column != 35)
            return false;

        return true;
    }

    private void PrintLights()
    {
        if (_debugging)
        {
            int maxIdLength = lights.Max(l => l.Id).ToString().Length;
            int maxRow = lights.Max(l => l.Row);

            for (int row = 0; row <= maxRow; row++)
            {
                var rowLights = lights.Where(l => l.Row == row)
                    .OrderBy(l => l.Column)
                    .Select(l => l.Id.ToString().PadLeft(maxIdLength, '0'));

                WriteLine(string.Join('-', rowLights));

                if (row != maxRow)
                {
                    int halfPad = (int)Math.Floor((decimal)maxIdLength / 2);

                    for (int padding = 0; padding < halfPad; padding++)
                    {
                        Write(" ");
                    }

                    for (int drop = 0; drop <= rowLights.Count() - 1; drop++)
                    {
                        Write("|".PadRight(maxIdLength + 1, ' '));
                    }
                }
                Write("\n");
            }
        }
    }
}
