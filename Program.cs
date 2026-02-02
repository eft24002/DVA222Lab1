using System;

class Program
{
    static void Main()
    {
        //Task 1
        //Stack64U stack = new Stack64U();

        //Task 2
        Stack64UList stack = new Stack64UList();

        ulong data;

        while (true)
        {
            
            Console.WriteLine("1. Push\n2. Pop\n3. Peek\n4. Is empty\n5. Stack length\n6. Minimun value");
            data = Convert.ToUInt64(Console.ReadLine());

            switch (data)
            {
                case 1:
                    Console.WriteLine("Enter value to push:");
                    data = Convert.ToUInt64(Console.ReadLine());

                    stack.push(data);
                    Console.WriteLine("Value pushed");
                 
                    break;

                case 2:
                    stack.pop();
                    Console.WriteLine("Pop sucess");
                
                    break;

                case 3:
                    Console.WriteLine("Top value is: " + stack.peek());

                    break;

                case 4:
                    if (stack.isEmpty() ==1) Console.WriteLine("Stack is empty");

                    else Console.WriteLine("Stack is not empty");
                    
                    break;

                case 5:
                    Console.WriteLine("Stack length is: " + stack.stackLength());  
                    
                    break;

                case 6:
                    Console.WriteLine("Minimum value is: " + stack.minValue());

                    break;

                //Task1
                /*case 7:
                    Console.WriteLine("Stack capacity is: " + stack.stackCapacity());
                    break;*/
            }
        }
    }
}
