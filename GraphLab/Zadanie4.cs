using System;

public static class Zadanie4
{
    public static void Execute()
    {
        BinaryTreeNode root = new BinaryTreeNode("A")
        {
            Left = new BinaryTreeNode("B")
            {
                Left = new BinaryTreeNode("D"),
                Right = new BinaryTreeNode("E")
                {
                    Left = new BinaryTreeNode("H")
                    {
                        Right = new BinaryTreeNode("G")
                    }
                }
            },
            Right = new BinaryTreeNode("C")
            {
                Right = new BinaryTreeNode("F")
                {
                    Right = new BinaryTreeNode("I")
                }
            }
        };

        Console.Write("Прямой обход: ");
        PreOrder(root);
        Console.WriteLine();

        Console.Write("Симметричный обход: ");
        InOrder(root);
        Console.WriteLine();

        Console.Write("Обратный обход: ");
        PostOrder(root);
        Console.WriteLine();
    }

    private static void PreOrder(BinaryTreeNode node)
    {
        if (node == null) return;
        Console.Write(node.Value + " ");
        PreOrder(node.Left);
        PreOrder(node.Right);
    }

    private static void InOrder(BinaryTreeNode node)
    {
        if (node == null) return;
        InOrder(node.Left);
        Console.Write(node.Value + " ");
        InOrder(node.Right);
    }

    private static void PostOrder(BinaryTreeNode node)
    {
        if (node == null) return;
        PostOrder(node.Left);
        PostOrder(node.Right);
        Console.Write(node.Value + " ");
    }
}