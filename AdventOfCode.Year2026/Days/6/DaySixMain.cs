using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DaySix;

public class DaySixMain() : AdventOfCodeDay(Day.Six, false)
{
    private List<Light> _lights = [];

    public override async Task Run()
    {
        var linesOfInput = await LoadFile();
        Dictionary<int, Light> lightConnections = new();

        foreach (var line in linesOfInput)
        {
            var parts = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
            var id = int.Parse(parts.First());
            var connections = parts.Last().Split(',').Select(int.Parse);
            foreach (var connection in connections)
            {
                if (lightConnections.TryGetValue(id, out var value))
                    value.Connections.Add(connection);
                else
                    lightConnections.Add(id, new Light { Id = id, Connections = [connection] });

                if (lightConnections.TryGetValue(connection, out value))
                    value.Connections.Add(id);
                else
                    lightConnections.Add(connection, new Light { Id = connection, Connections = [id] });
            }
        }

        _lights = [.. lightConnections.Select(l => l.Value)];

        MapGrid();
        PrintLights();

        var maxRow = _lights.Max(l => l.Row);
        var maxCol = _lights.Max(l => l.Column);

        var midRow = maxRow / 2;
        var midCol = maxCol / 2;

        var midpoint = _lights.Single(l => l.Row == midRow && l.Column == midCol);

        SetResult1(midpoint.Id);

        //Rotate + Flip + Shift Grid
        var flipped = false;
        var rotations = 0;
        ShiftAboutTarget(1, 47, 30);
        while (!OrientationValid())
        {
            RotateGridClockwise();
            rotations++;

            switch (rotations)
            {
                case 4 when !flipped:
                    FlipVertical();
                    rotations = 0;
                    flipped = true;
                    break;
                case 4 when flipped:
                    //End of the line hombre
                    throw new IndexOutOfRangeException("What the fuck do I do with this grid?");
            }

            ShiftAboutTarget(1, 47, 30);
        }

        WriteLine($"Found after{(flipped ? " flipping grid and " : " ")}rotating {rotations} times");

        var point = _lights.Single(l => l.Id == 2026);
        SetResult2($"{point.Row},{point.Column}");

        await base.Run();
    }

    private void MapGrid()
    {
        //Start a corner and work your way outward along edge pieces that have 3 connections
        var corners = _lights.Where(l => l.Connections.Count == 2).ToList();
        var edges = _lights.Where(l => l.Connections.Count == 3).ToList();

        var currentLight = corners.First();
        currentLight.Mapped = true;

        var direction = Direction.Right;
        while (corners.Any(c => !c.Mapped) || edges.Any(e => !e.Mapped))
        {
            var hitCorner = false;

            var possibleCorners = corners.Where(e => currentLight.Connections.Contains(e.Id) && !e.Mapped).ToList();
            var possibleEdges = edges.Where(e => currentLight.Connections.Contains(e.Id) && !e.Mapped).ToList();
            
            Light? nextLight;
            if (possibleCorners.Count > 0)
            {
                nextLight = possibleCorners.Single();
                hitCorner = true;
            }
            else if (possibleEdges.Count > 0)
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

        var maxRow = corners.Max(c => c.Row);
        var maxCol = corners.Max(c => c.Column);

        for (var row = 1; row < maxRow; row++)
        {
            for (var col = 1; col < maxCol; col++)
            {
                //We are working left to right, so we should always know the light above and to the left
                var above = _lights.First(l => l.Row == row - 1 && l.Column == col && l.Mapped);
                var left = _lights.First(l => l.Row == row && l.Column == col - 1 && l.Mapped);

                var lightAtThisPos = _lights.Single(l =>
                    l is { Mapped: false, Connections.Count: 4 } && l.Connections.Contains(above.Id) &&
                    l.Connections.Contains(left.Id));

                lightAtThisPos.Column = col;
                lightAtThisPos.Row = row;
                lightAtThisPos.Mapped = true;
            }
        }
    }

    private void RotateGridClockwise()
    {
        var rowCount = _lights.Max(l => l.Row);
        foreach (var light in _lights)
        {
            (light.Row, light.Column) = (light.Column, rowCount - 1 - light.Row);
        }
    }

    private void FlipVertical()
    {
        int rowCount = _lights.Max(l => l.Row);
        foreach (var light in _lights)
        {
            light.Row = rowCount - 1 - light.Row;
        }
    }

    private void ShiftAboutTarget(int id, int row, int col)
    {
        var targetCell = _lights.Single(l => l.Id == id);
        var rowShift = row - targetCell.Row;
        var colShift = col - targetCell.Column;

        foreach (var light in _lights)
        {
            light.Row = light.Row + rowShift;
            light.Column = light.Column + colShift;
        }
    }

    private bool OrientationValid()
    {
        var firstCell = _lights.Single(l => l.Id == 1);
        if (firstCell.Row != 47 || firstCell.Column != 30)
            return false;

        var secondCell = _lights.Single(l => l.Id == 2);
        if (secondCell.Row != 29 || secondCell.Column != 59)
            return false;

        var thirdCell = _lights.Single(l => l.Id == 3);
        return thirdCell is { Row: 56, Column: 35 };
    }

    private void PrintLights()
    {
        if (!DebugMode) return;
        
        var maxIdLength = _lights.Max(l => l.Id).ToString().Length;
        var maxRow = _lights.Max(l => l.Row);

        for (var row = 0; row <= maxRow; row++)
        {
            var rowLights = _lights.Where(l => l.Row == row)
                .OrderBy(l => l.Column)
                .Select(l => l.Id.ToString().PadLeft(maxIdLength, '0'))
                .ToList();

            WriteLine(string.Join('-', rowLights));

            if (row != maxRow)
            {
                var halfPad = (int)Math.Floor((decimal)maxIdLength / 2);

                for (var padding = 0; padding < halfPad; padding++)
                {
                    Write(" ");
                }

                for (var drop = 0; drop <= rowLights.Count - 1; drop++)
                {
                    Write("|".PadRight(maxIdLength + 1, ' '));
                }
            }

            Write("\n");
        }
    }
}