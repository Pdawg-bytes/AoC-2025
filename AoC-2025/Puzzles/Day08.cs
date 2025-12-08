using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day08 : IPuzzle
    {
        public int PuzzleID => 8;


        public string FindAnswer(byte part)
        {
            (int x, int y, int z)[] points = [..Day8Input.Split("\r\n").Select(line =>
            {
                int firstComma = line.IndexOf(',');
                int lastComma  = line.IndexOf(',', firstComma + 1);

                ReadOnlySpan<char> span = line.AsSpan();
                return (int.Parse(span[0..firstComma]), int.Parse(span[(firstComma + 1)..lastComma]), int.Parse(span[(lastComma + 1)..]));
            })];

            var pairs = new List<(long dist2, int i, int j)>(points.Length * (points.Length - 1) / 2);
            for (int i = 0; i < points.Length; i++)
            {
                for (int j = i + 1; j < points.Length; j++)
                {
                    long dx    = points[i].x - points[j].x;
                    long dy    = points[i].y - points[j].y;
                    long dz    = points[i].z - points[j].z;
                    long dist2 = dx * dx + dy * dy + dz * dz;
                    pairs.Add((dist2, i, j));
                }
            }

            pairs.Sort((a, b) => a.dist2.CompareTo(b.dist2));

            if (part == 1)
            {
                const int maxSize = 1000;
                if (pairs.Count > maxSize)
                    pairs.RemoveRange(maxSize, pairs.Count - maxSize);
            }

            int groups   = points.Length;
            UnionFind uf = new(groups);

            foreach (var (dist2, i, j) in pairs)
            {
                if (uf.Union(i, j))
                {
                    groups--;
                    // Part 2
                    if (groups == 1 && part != 1)
                        return ((ulong)points[i].x * (ulong)points[j].x).ToString();
                }
            }

            // Part 1
            return Enumerable.Range(0, points.Length)
                   .Select(uf.Find)
                   .Distinct()
                   .Select(uf.GetSize)
                   .OrderByDescending(s => s)
                   .Take(3)
                   .Aggregate(1, (acc, val) => acc * val)
                   .ToString();
        }


        private class UnionFind
        {
            private readonly int[] _parent;
            private readonly int[] _size;

            internal UnionFind(int n)
            {
                _parent = [..Enumerable.Range(0, n)];
                _size   = [..Enumerable.Repeat(1, n)];
            }

            internal int Find(int x)
            {
                int[] p = _parent;

                while (p[x] != x)
                {
                    p[x] = p[p[x]];
                    x    = p[x];
                }

                return x;
            }

            internal bool Union(int a, int b)
            {
                int rootA = Find(a), rootB = Find(b);
                if (rootA == rootB) return false;

                if (_size[rootA] < _size[rootB])
                {
                    _parent[rootA] = rootB;
                    _size[rootB]  += _size[rootA];
                }
                else
                {
                    _parent[rootB] = rootA;
                    _size[rootA]  += _size[rootB];
                }

                return true;
            }

            internal int GetSize(int x) => _size[Find(x)];
        }
    }
}