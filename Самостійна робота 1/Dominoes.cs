using System.Collections.Generic;
using System.Linq;

public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        var stones = dominoes.ToList();
        if (stones.Count == 0)
        {
            return true;
        }

        var adjacency = new Dictionary<int, List<int>>();
        foreach (var (a, b) in stones)
        {
            if (!adjacency.ContainsKey(a)) adjacency[a] = new List<int>();
            if (!adjacency.ContainsKey(b)) adjacency[b] = new List<int>();
            adjacency[a].Add(b);
            adjacency[b].Add(a);
        }

        if (adjacency.Values.Any(neighbors => neighbors.Count % 2 != 0))
        {
            return false;
        }

        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        int start = stones[0].Item1;

        visited.Add(start);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            foreach (int next in adjacency[current])
            {
                if (visited.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return visited.Count == adjacency.Count;
    }
}