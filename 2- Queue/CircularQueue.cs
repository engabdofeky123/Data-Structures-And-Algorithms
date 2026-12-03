using System;
using System.Collections.Generic;
using System.Text;

namespace _2__Queue
{
    internal class CircularQueue<T>
    {
        private T[] items;
        private int front;
        private int rear;
        public CircularQueue() 
        {
            items = new T[1000];
            front = -1;
            rear = -1;
        }
        public void Enqueue(T item)
        {
            if (IsFull())
                return;
            else if (IsEmpty())
                front = rear = 0;
            else
                rear = (rear + 1) % items.Length;
            items[rear] = item;
        }
        public void Dequeue()
        {
            if (IsEmpty())
                return;
            else if (front == rear)
                front = rear = -1;
            else
                front = (front + 1) % items.Length;
        }

        public T Front()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Queue is empty");
            return items[front];
        }
        public bool IsEmpty()
        {
            return front == -1 && rear == -1;
        }
        public bool IsFull()
        {
            return (rear + 1) % items.Length == front;  
        }
    }
}
