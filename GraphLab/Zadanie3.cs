using System;

public static class Zadanie3
{
    public static void Execute()
    {
        int[,] matrix = GraphData.WeightMatrix;
        string[] names = GraphData.VertexNames;
        int n = matrix.GetLength(0);

        int source = 5; // Индекс вершины 'f'

        int[] distance = new int[n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            distance[i] = GraphData.INF;
            visited[i] = false;
        }

        distance[source] = 0;

        for (int count = 0; count < n - 1; count++)
        {
            int u = MinDistance(distance, visited, n);
            if (u == -1 || distance[u] == GraphData.INF) break;

            visited[u] = true;

            for (int v = 0; v < n; v++)
            {
                if (!visited[v] && matrix[u, v] != GraphData.INF && distance[u] != GraphData.INF)
                {
                    int newDist = distance[u] + matrix[u, v];
                    if (newDist < distance[v])
                    {
                        distance[v] = newDist;
                    }
                }
            }
        }

        Console.WriteLine("Кратчайшие пути из вершины f:");
        for (int i = 0; i < n; i++)
        {
            string distStr = distance[i] == GraphData.INF ? "INF" : distance[i].ToString();
            Console.WriteLine($"До вершины {names[i]}: {distStr}");
        }
    }

    private static int MinDistance(int[] distance, bool[] visited, int n)
    {
        int min = GraphData.INF;
        int minIndex = -1;

        for (int v = 0; v < n; v++)
        {
            if (!visited[v] && distance[v] <= min)
            {
                min = distance[v];
                minIndex = v;
            }
        }

        return minIndex;
    }
}