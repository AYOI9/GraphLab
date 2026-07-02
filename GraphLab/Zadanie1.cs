using System;

public static class Zadanie1
{
    private static int time = 0;

    public static void Execute()
    {
        int[,] matrix = GraphData.DfsMatrix;
        string[] names = GraphData.DfsVertexNames;
        int n = matrix.GetLength(0);

        int[] pre = new int[n];
        int[] post = new int[n];
        int[] visited = new int[n];

        time = 0;

        for (int i = 0; i < n; i++)
        {
            if (visited[i] == 0)
            {
                Dfs(i, matrix, names, pre, post, visited, n);
            }
        }

        Console.WriteLine("Временные метки обработки вершин:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Вершина {names[i]}: pre = {pre[i]}, post = {post[i]}");
        }

        Console.WriteLine("\nКлассификация рёбер графа:");
        for (int u = 0; u < n; u++)
        {
            for (int v = 0; v < n; v++)
            {
                if (matrix[u, v] == 1)
                {
                    string edgeType = "Перекрёстное";

                    if (pre[u] < pre[v] && post[u] > post[v])
                    {
                        edgeType = "Древесное / Прямое";
                    }
                    else if (pre[u] > pre[v] && post[u] < post[v])
                    {
                        edgeType = "Обратное";
                    }

                    Console.WriteLine($"Ребро {names[u]} -> {names[v]}: {edgeType}");
                }
            }
        }
    }

    private static void Dfs(int u, int[,] matrix, string[] names, int[] pre, int[] post, int[] visited, int n)
    {
        visited[u] = 1;
        time++;
        pre[u] = time;

        for (int v = 0; v < n; v++)
        {
            if (matrix[u, v] == 1 && visited[v] == 0)
            {
                Dfs(v, matrix, names, pre, post, visited, n);
            }
        }

        visited[u] = 2;
        time++;
        post[u] = time;
    }
}