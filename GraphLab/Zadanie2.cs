using System;
using System.Collections.Generic;

public static class Zadanie2
{
    public static void Execute()
    {
        int[,] matrix = GraphData.BfsMatrix;
        string[] names = GraphData.BfsVertexNames;
        int n = matrix.GetLength(0);

        bool[,] reachable = new bool[n, n];
        for (int i = 0; i < n; i++)
        {
            bool[] visited = Bfs(i, matrix, n);
            for (int j = 0; j < n; j++)
            {
                reachable[i, j] = visited[j];
            }
        }

        bool hasCycle = false;
        List<string> cyclicEdges = new List<string>();

        for (int u = 0; u < n; u++)
        {
            for (int v = 0; v < n; v++)
            {
                if (matrix[u, v] == 1)
                {
                    if (reachable[v, u])
                    {
                        hasCycle = true;
                        cyclicEdges.Add($"{names[u]} -> {names[v]}");
                    }
                }
            }
        }

        Console.WriteLine(hasCycle ? "Граф содержит циклы (циклический)." : "Граф не содержит циклов (ациклический).");

        Console.WriteLine("\nДуги, входящие в циклы (остальные исключены):");
        if (cyclicEdges.Count > 0)
        {
            foreach (var edge in cyclicEdges)
            {
                Console.WriteLine(edge);
            }
        }
        else
        {
            Console.WriteLine("Нет дуг, входящих в циклы.");
        }
    }

    private static bool[] Bfs(int start, int[,] matrix, int n)
    {
        bool[] visited = new bool[n];
        Queue<int> queue = new Queue<int>();

        for (int i = 0; i < n; i++)
        {
            if (matrix[start, i] == 1)
            {
                queue.Enqueue(i);
                visited[i] = true;
            }
        }

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            for (int v = 0; v < n; v++)
            {
                if (matrix[u, v] == 1 && !visited[v])
                {
                    visited[v] = true;
                    queue.Enqueue(v);
                }
            }
        }

        return visited;
    }
}