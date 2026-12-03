using System;
using System.Collections.Generic;
using System.Linq;

public static class Forth
{
    public static string Evaluate(string[] instructions)
    {
        var stack = new Stack<int>();
        var words = CreateBuiltInWords();

        foreach (string instruction in instructions)
        {
            string[] tokens = instruction.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];

                if (token == ":")
                {
                    if (i + 1 >= tokens.Length)
                    {
                        throw new InvalidOperationException("Missing word name in definition.");
                    }

                    string wordName = tokens[++i];
                    if (int.TryParse(wordName, out _))
                    {
                        throw new InvalidOperationException("Cannot redefine numbers.");
                    }

                    var compiled = new List<Action<Stack<int>>>();
                    bool closed = false;

                    while (++i < tokens.Length)
                    {
                        string bodyToken = tokens[i];
                        if (bodyToken == ";")
                        {
                            closed = true;
                            break;
                        }

                        if (int.TryParse(bodyToken, out int literal))
                        {
                            compiled.Add(s => s.Push(literal));
                        }
                        else if (words.TryGetValue(bodyToken, out var existingOps))
                        {
                            compiled.AddRange(existingOps);
                        }
                        else
                        {
                            throw new InvalidOperationException($"Unknown word: {bodyToken}");
                        }
                    }

                    if (!closed)
                    {
                        throw new InvalidOperationException("Unterminated word definition.");
                    }

                    words[wordName] = compiled;
                }
                else if (int.TryParse(token, out int number))
                {
                    stack.Push(number);
                }
                else if (words.TryGetValue(token, out var ops))
                {
                    foreach (var op in ops)
                    {
                        op(stack);
                    }
                }
                else
                {
                    throw new InvalidOperationException($"Unknown word: {token}");
                }
            }
        }

        return string.Join(" ", stack.Reverse());
    }

    private static Dictionary<string, List<Action<Stack<int>>>> CreateBuiltInWords()
    {
        return new Dictionary<string, List<Action<Stack<int>>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["+"] = new() { s => BinaryOp(s, (a, b) => a + b) },
            ["-"] = new() { s => BinaryOp(s, (a, b) => a - b) },
            ["*"] = new() { s => BinaryOp(s, (a, b) => a * b) },
            ["/"] = new() { s => BinaryOp(s, (a, b) => a / b) },
            ["DUP"] = new()
            {
                s =>
                {
                    EnsureCount(s, 1);
                    s.Push(s.Peek());
                }
            },
            ["DROP"] = new()
            {
                s =>
                {
                    EnsureCount(s, 1);
                    s.Pop();
                }
            },
            ["SWAP"] = new()
            {
                s =>
                {
                    EnsureCount(s, 2);
                    int b = s.Pop();
                    int a = s.Pop();
                    s.Push(b);
                    s.Push(a);
                }
            },
            ["OVER"] = new()
            {
                s =>
                {
                    EnsureCount(s, 2);
                    int b = s.Pop();
                    int a = s.Peek();
                    s.Push(b);
                    s.Push(a);
                }
            }
        };
    }

    private static void BinaryOp(Stack<int> stack, Func<int, int, int> op)
    {
        EnsureCount(stack, 2);
        int b = stack.Pop();
        int a = stack.Pop();
        stack.Push(op(a, b));
    }

    private static void EnsureCount(Stack<int> stack, int required)
    {
        if (stack.Count < required)
        {
            throw new InvalidOperationException("Stack underflow.");
        }
    }
}