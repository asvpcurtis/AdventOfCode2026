namespace AdventOfCode;

public class Graph<T> where T : notnull
{
    private Dictionary<T,HashSet<T>> _graph;
    public Graph()
    {
        _graph = new Dictionary<T, HashSet<T>>();
    }
    public HashSet<T> GetVertices()
    {
        return _graph.Keys.ToHashSet();
    }
    public HashSet<T> GetEdges(T vertex)
    {
        return _graph[vertex];
    }
    public void AddEdge(T from, T to)
    {
        if (!_graph.ContainsKey(from))
        {
            _graph.Add(from, []);
        }
        _graph[from].Add(to);
        if (!_graph.ContainsKey(to))
        {
            _graph.Add(to, []);
        }
        _graph[to].Add(from);
    }
}
public static class Day6
{
    private static Dictionary<string, int> ManhattanMap(Graph<string> graph, string start)
    {
        var map = new Dictionary<string,int>();
        var queue = new Queue<(string id,int d)>();
        queue.Enqueue((start, 0));
        while (queue.Count > 0)
        {
            var v = queue.Dequeue();
            if (!map.ContainsKey(v.id))
            {
                map.Add(v.id,v.d);
                foreach (var edge in graph.GetEdges(v.id))
                {
                    queue.Enqueue((edge,v.d + 1));
                }
            }
        }
        return map;
    }
    
    private static Graph<string> ConstructGraph(string[] input)
    {
        var graph = new Graph<string>();
        foreach (var line in input)
        {
            var split = line.Split('-');
            var from = split[0];
            var toList = split[1].Split(',');
            foreach (var to in toList)
            {
                graph.AddEdge(from, to);
            }
        }
        return graph;
    }

    public static string Part1(string[] input)
    {
        var graph = ConstructGraph(input);
        var corner = graph.GetVertices()
            .First(v => graph.GetEdges(v).Count == 2);
        var length = (int)Math.Sqrt(graph.GetVertices().Count);
        var middleLength = (length - 1) / 2;
        var middle = DiagonalTraversal(graph, corner, middleLength);


        return middle;
    }

    private static string DiagonalTraversal(Graph<string> graph, string corner, int length)
    {
        var visited = new HashSet<string>();
        var curr = corner;
        for (var i = 0; i < length; i++)
        {
            var branches = graph.GetEdges(curr).Where(v => !visited.Contains(v)).ToList();
            visited.Add(branches[0]);
            visited.Add(branches[1]);
            
            var next = graph.GetEdges(branches[0])
                .Intersect(graph.GetEdges(branches[1])).
                First(v => v != curr);
            curr = next;
        }

        return curr;
    }

    private static HashSet<(int x, int y)> Candidates(int x, int y, int d)
    {
        var candidates = new HashSet<(int x, int y)>();
        if (d == 0)
        {
            candidates.Add((x,y));
        }
        for (var i = 0; i < d; i++)
        {
            var rem = d - i;
            candidates.Add((x + i, y - rem));
            candidates.Add((x + rem, y + i));
            candidates.Add((x - i, y + rem));
            candidates.Add((x - rem, y - i));
        }
        return candidates;
    }
    public static (int x, int y) Part2(string[] input)
    {
        var graph = ConstructGraph(input);
        
        var triangulators = new Dictionary<string, (int x, int y)>();
        triangulators.Add("1", (47, 30));
        triangulators.Add("2", (29, 59));
        triangulators.Add("3", (56, 35));
        
        foreach (var vertex in graph.GetVertices())
        {
            if (triangulators.ContainsKey(vertex))
            {
                continue;
            }
            var map = ManhattanMap(graph, vertex);

            var o = triangulators
                .Select(t => Candidates(t.Value.x, t.Value.y, map[t.Key]))
                .ToList();
            var intersect = o[0];
            foreach (var c in o)
            {
                intersect = intersect.Intersect(c).ToHashSet();
                if (intersect.Count == 1)
                {
                    triangulators.Add(vertex, intersect.First());
                    break;
                }
            }
        }
        return triangulators["2026"];
    }
}