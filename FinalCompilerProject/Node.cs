using CompilerProject;
using System.Collections.Generic;

public class Node
{
    public string Name;             
    public Token Token;              
    public List<Node> Children = new List<Node>();

    public Node(string name)
    {
        Name = name;
    }

    public Node(string name, Token token)
    {
        Name = name;
        Token = token;
    }

    public void Add(Node child)
    {
        if (child != null)
            Children.Add(child);
    }
}