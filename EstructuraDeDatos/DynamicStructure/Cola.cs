using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EstructuraDeDatos.DynamicStructure
{
    public class NodeCola<T> where T : class
    {
        public T Data { get; set; }
        public NodeCola<T> Next { get; set; }

        public NodeCola(T data)
        {
            Data = data;
        }
    }

    public class Cola<T>: IEnumerable<T> where T: class
    {
        public NodeCola<T> Front { get; set; }
        public NodeCola<T> Rail { get; set; }
        public int Count { get; private set; }
        public bool IsEmpty
        {
            get
            {
                return Front == null;
            }
        }
        public T Peek()
        {
            return Front.Data;
        }

        public bool Exist(Predicate<T> check)
        {
            NodeCola<T> temp = Front;

            while (temp != null)
            {
                if (check(temp.Data))
                {
                    return true;
                }

                temp = temp.Next;
            }

            return false;
        }

        public void EnQueue(T data)
        {
            NodeCola<T> n = new NodeCola<T>(data);
            if (IsEmpty)
            {
                Front = Rail = n;
            } else
            {
                Rail.Next = n;
                Rail = n;
            }

            Count++;
        }

        public T DeQueue()
        {
            if (!IsEmpty)
            {
                NodeCola<T> front = Front;

                Front = Front.Next;

                if (IsEmpty)
                {
                    Rail = null;
                }

                Count--;
                return front.Data;
            }

            return null;
        }

        public IEnumerator<T> GetEnumerator()
        {
            NodeCola<T> temp = Front;
            while(temp != null)
            { 
                yield return temp.Data;
                temp = temp.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
