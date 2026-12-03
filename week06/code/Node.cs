public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // Duplicates are not allowed (sorted set), so ignore them
        if (value == Data)
            return;

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // Found it
        if (value == Data)
            return true;

        // Smaller values live on the left, bigger ones on the right
        if (value < Data)
            return Left is not null && Left.Contains(value);

        return Right is not null && Right.Contains(value);
    }

    public int GetHeight()
    {
        // An empty subtree has height 0
        var leftHeight = Left?.GetHeight() ?? 0;
        var rightHeight = Right?.GetHeight() ?? 0;

        // This node counts as 1, plus the taller of the two subtrees
        return 1 + Math.Max(leftHeight, rightHeight);
    }
}