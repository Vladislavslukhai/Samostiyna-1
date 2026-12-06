using System;
using System.IO;
using System.Linq;
using System.Text;

// 1. RotationalCipher
Console.WriteLine("1. RotationalCipher: " + RotationalCipher.Rotate("omg", 5));

// 2. CircularBuffer
var buffer = new CircularBuffer<int>(3);
buffer.Write(1);
buffer.Write(2);
buffer.Write(3);
buffer.Overwrite(4);
Console.WriteLine($"2. CircularBuffer: {buffer.Read()}, {buffer.Read()}, {buffer.Read()}");

// 3. Clock
var clock = new Clock(10, 0).Add(3).Subtract(15);
Console.WriteLine("3. Clock: " + clock);

// 4. SpiralMatrix
int[,] matrix = SpiralMatrix.GetMatrix(3);
Console.WriteLine("4. SpiralMatrix (3x3):");
for (int r = 0; r < matrix.GetLength(0); r++)
{
    for (int c = 0; c < matrix.GetLength(1); c++)
    {
        Console.Write($"{matrix[r, c],3}");
    }
    Console.WriteLine();
}

// 5. MatchingBrackets
Console.WriteLine($"5. MatchingBrackets: {MatchingBrackets.IsPaired("{what is (42)}?")}, {MatchingBrackets.IsPaired("[text}")}");

// 6. Tournament
string matchInput = "Allegoric Alaskans;Blithering Badgers;win\nDevastating Donkeys;Courageous Californians;draw";
using var inStream = new MemoryStream(Encoding.UTF8.GetBytes(matchInput));
using var outStream = new MemoryStream();
Tournament.Tally(inStream, outStream);
Console.WriteLine("6. Tournament:\n" + Encoding.UTF8.GetString(outStream.ToArray()));

// 7. Forth
Console.WriteLine("7. Forth: " + Forth.Evaluate(["1 2 + 4 *"]));

// 8. Dominoes
Console.WriteLine($"8. Dominoes: {Dominoes.CanChain([(1, 2), (2, 3), (3, 1)])}, {Dominoes.CanChain([(1, 2), (4, 1), (2, 3)])}");

// 9. Acronym
Console.WriteLine("9. Acronym: " + Acronym.Abbreviate("Portable Network Graphics"));

// 10. VariableLengthQuantity
uint[] encoded = VariableLengthQuantity.Encode([0x2000u]);
uint[] decoded = VariableLengthQuantity.Decode(encoded);
Console.WriteLine($"10. VLQ: [{string.Join(" ", encoded.Select(b => $"{b:X2}"))}] -> {decoded[0]}");