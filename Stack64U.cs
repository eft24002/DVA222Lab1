using System;

class Stack64U
{
    private ulong[] stack = new ulong[5];
    private ulong[] minimum = new ulong[5];
    private long top = -1;

    public void Push(ulong value)
    {
        if (top + 1 == stack.Length) Resize(stack.Length * 2);

        top++;

        stack[top] = value;

        if (top == 0) minimum[top] = value;

        else if (value < minimum[top - 1]) minimum[top] = value;

        else minimum[top] = minimum[top - 1];
    }

    public int Pop()
    {
        if (top == stack.Length / 2) Resize(stack.Length / 2);

        if (IsEmpty()) throw new Exception("The array is empty");

        else
        {
            top--;
            return 1;
        }
    }

    public int Peek()
    {
        if (IsEmpty()) throw new Exception("The array is empty");

        else return (int)stack[top];
    }

    public bool IsEmpty()
    {
        if (top == -1) return true;
        else return false;

    }

    public int StackLength()
    {
        return (int)top + 1;
    }

    public int MinValue()
    {
        if (IsEmpty()) throw new Exception("The array is empty");
        return (int)minimum[top];
    }

    public int StackCapacity()
    {
        return stack.Length;
    }

    private void Resize(int newSize)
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
