using System;

class Stack64U
{
    private ulong[] stack = new ulong[5];
    private ulong[] minimum = new ulong[5];
    private long top = -1;

    private void resize()
    {
        ulong[] newStack;
        ulong[] newMinimum;

        if (top == stack.Length - 1)
        {
            newStack = new ulong[stack.Length * 2];
            newMinimum = new ulong[minimum.Length * 2];
            for (int i = 0; i <= top; i++)
            {
                newStack[i] = stack[i];
                newMinimum[i] = minimum[i];
            }
        }
        else
        {
            newStack = new ulong[stack.Length / 2];
            newMinimum = new ulong[minimum.Length / 2]; 
            for (int i = 0; i <= top/2; i++)
            {
                newStack[i] = stack[i];
                newMinimum[i] = minimum[i];
            }
        }   

        stack = newStack;
        minimum = newMinimum;
    }

    public ulong push(ulong value)
    {
        if (top + 1 == stack.Length) resize();

        top++;

        stack[top] = value;

        if (top == 0) minimum[top] = value;

        else if (value < minimum[top - 1]) minimum[top] = value;

        else minimum[top] = minimum[top - 1];

        return 1;
    }

    public int pop()
    {
        if (top == stack.Length/2) resize();

        if (top == -1) throw new Exception("The array is empty");

        else
        {
            top--;
            return 1;
        }
    }

    public int? peek()
    {
        if (top == -1) throw new Exception("The array is empty");

        else return (int)stack[top];
    }

    public int isEmpty()
    {
        if (top == -1) return 1;
        else return 0;

    }

    public int stackLength()
    {
        return (int)top + 1;
    }

    public int? minValue()
    {
        if (top != -1) return (int)minimum[top];
        else throw new Exception("The array is empty");
    }

    public int stackCapacity()
    {
        return stack.Length;
    }
}
