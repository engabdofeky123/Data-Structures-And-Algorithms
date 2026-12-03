using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructuresAndAlgorithms
{
    /// <summary>
    /// A simple implementation of a stack data structure.
    /// </summary>
    internal class Stack<T>
    {
        T[] items;
        int top;

        public Stack()
        {
            items = new T[100];
            top = -1;
        }

        public void Push(T item)
        {
            if (top == items.Length - 1)
                throw new InvalidOperationException("Stack is full");

            top += 1;
            items[top] = item;
        }

        public void Pop()
        {
            if (top == -1)
                throw new InvalidOperationException("Stack is empty");
            top -= 1;
        }

       public T Top()
        {
            if (top == -1)
                throw new InvalidOperationException("Stack is empty");
            return items[top];
        }   

        public T Peek()
        {
            if (top == -1)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return items[top];
        }

        public bool IsEmpty()
        {
            return top == -1;
        }
    }
}