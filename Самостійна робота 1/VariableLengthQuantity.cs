using System;
using System.Collections.Generic;

public static class VariableLengthQuantity
{
    public static uint[] Encode(uint[] numbers)
    {
        var result = new List<uint>();

        foreach (uint number in numbers)
        {
            var encoded = new List<uint>();
            uint value = number;

            encoded.Add(value & 0x7Fu);
            value >>= 7;

            while (value > 0)
            {
                encoded.Add((value & 0x7Fu) | 0x80u);
                value >>= 7;
            }

            encoded.Reverse();
            result.AddRange(encoded);
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        var result = new List<uint>();
        uint current = 0;
        bool inProgress = false;

        foreach (uint b in bytes)
        {
            inProgress = true;
            current = (current << 7) | (b & 0x7Fu);

            if ((b & 0x80u) == 0)
            {
                result.Add(current);
                current = 0;
                inProgress = false;
            }
        }

        if (inProgress)
        {
            throw new InvalidOperationException("Incomplete byte sequence.");
        }

        return result.ToArray();
    }
}