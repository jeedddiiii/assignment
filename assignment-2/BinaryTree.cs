using System;

class Node 
{
    public int Data { get; set; }
    public Node Left { get; set; }
    public Node Right { get; set; }
}

class Program 
{
    public static void Main()
    {
        var root = new Node
        {
            Data = 1,
            Left = new Node 
            {
                Data = 2,
                Left = new Node 
                {
                    Data = 4,
                },
                Right = new Node 
                {
                    Data = 5,
                },
            },
            Right = new Node 
            {
                Data = 3
            },
        };
        
        func(root);
        Console.WriteLine();
    }
    
    static void func(Node root)
    {
        if (root == null)
            return;
        
        func(root.Left);              
        Console.Write(root.Data + " "); 
        func(root.Right);             
    }
}