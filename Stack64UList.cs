using System;
using System.Collections.Generic;

class Stack64UList
{
    private List<ulong> stack = new List<ulong>();
    private List<ulong> minimum = new List<ulong>();

    public void push(ulong value)
    {
        stack.Add(value);

        if (stack.Count - 1 == 0) minimum.Add(value);

        else if (value < minimum[minimum.Count - 1]) minimum.Add(value);

        else minimum.Add(minimum[minimum.Count - 1]);
    }

    public ulong pop()
    {
        if (isEmpty()) throw new Exception("The array is empty");

        ulong value = stack[stack.Count - 1];
        stack.RemoveAt(stack.Count - 1);
        minimum.RemoveAt(minimum.Count - 1);
        return value;
    }

    public ulong peek()
    {
        if (isEmpty()) throw new Exception("The array is empty");
        return stack[stack.Count - 1];
    }

    public bool isEmpty()
    {
        if (stack.Count == 0) return true;
        return false;
    }

    public int stackLength()
    {
        return stack.Count;
    }

    public ulong minValue()
    {
        if (isEmpty()) throw new Exception("The array is empty");
        else return minimum[minimum.Count - 1];

    }
}
