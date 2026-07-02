public static class GraphData
{
    public static readonly int INF = int.MaxValue;

    // Задание 1. DFS Матрица смежности
    public static int[,] DfsMatrix = {
        { 0, 0, 0, 0, 0, 0, 0, 1 }, // A -> H
        { 0, 0, 0, 1, 0, 0, 0, 0 }, // B -> D
        { 0, 1, 0, 1, 0, 0, 0, 0 }, // C -> B, D
        { 0, 0, 0, 0, 0, 0, 0, 0 }, // D
        { 0, 0, 0, 1, 0, 0, 0, 0 }, // E -> D
        { 0, 0, 1, 1, 0, 0, 0, 0 }, // F -> C, D
        { 0, 0, 0, 0, 1, 0, 0, 0 }, // G -> E
        { 0, 0, 1, 0, 0, 1, 1, 0 }  // H -> C, F, G
    };
    public static string[] DfsVertexNames = { "A", "B", "C", "D", "E", "F", "G", "H" };

    // Задание 2. BFS Матрица смежности
    public static int[,] BfsMatrix = {
        { 0, 1, 0, 0, 1, 0, 0, 0 }, // A -> B, E
        { 0, 0, 0, 1, 1, 0, 0, 0 }, // B -> D, E
        { 0, 0, 0, 1, 0, 0, 0, 0 }, // C -> D
        { 0, 0, 1, 0, 0, 0, 0, 1 }, // D -> C, H
        { 0, 0, 0, 1, 0, 1, 0, 0 }, // E -> D, F
        { 0, 0, 0, 0, 0, 0, 1, 0 }, // F -> G
        { 0, 0, 0, 0, 0, 0, 0, 1 }, // G -> H
        { 0, 0, 0, 0, 0, 0, 0, 0 }  // H
    };
    public static string[] BfsVertexNames = { "A", "B", "C", "D", "E", "F", "G", "H" };

    // Задание 3. Матрица весов Дейкстры
    public static int[,] WeightMatrix = {
        { 3,   1,   1,   INF, 1,   INF, 1   },
        { 1,   0,   1,   1,   INF, 3,   INF },
        { INF, 2,   0,   4,   INF, 2,   INF },
        { INF, 2,   INF, 0,   4,   1,   INF },
        { 1,   INF, 5,   3,   0,   INF, 1   },
        { INF, 4,   2,   3,   INF, 0,   1   },
        { 3,   INF, INF, INF, 1,   2,   0   }
    };
    public static string[] VertexNames = { "a", "b", "c", "d", "e", "f", "g" };
}