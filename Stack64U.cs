using System;

class Stack64U
{
    private ulong[] stack = new ulong[5];
    private ulong[] minimum = new ulong[5];
    private long top = -1;

    public void push(ulong value)
    {
        if (top + 1 == stack.Length) resize(stack.Length * 2);

        top++;

        stack[top] = value;

        if (top == 0) minimum[top] = value;

        else if (value < minimum[top - 1]) minimum[top] = value;

        else minimum[top] = minimum[top - 1];
    }

    public int pop()
    {
        if (top == stack.Length / 2) resize(stack.Length / 2);

        if (isEmpty()) throw new Exception("The array is empty");

        else
        {
            top--;
            return 1;
        }
    }

    public int peek()
    {
        if (isEmpty()) throw new Exception("The array is empty");

        else return (int)stack[top];
    }

    public bool isEmpty()
    {
        if (top == -1) return true;
        else return false;

    }

    public int stackLength()
    {
        return (int)top + 1;
    }

    public int minValue()
    {
        if (isEmpty()) throw new Exception("The array is empty");
        return (int)minimum[top];
    }

    public int stackCapacity()
    {
        return stack.Length;
    }

    private void resize(int newSize)
    {
        ulong[] newStack;
        ulong[] newMinimum;

        newStack = new ulong[newSize];
        newMinimum = new ulong[newSize];
        for (int i = 0; i <= top; i++)
        {
            newStack[i] = stack[i];
            newMinimum[i] = minimum[i];
        }

        stack = newStack;
        minimum = newMinimum;
    }
}
