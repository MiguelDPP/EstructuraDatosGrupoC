using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EstructuraDeDatos.DynamicStructure
{
    /* Tarea: Transformar el arbol a Generico (delegate Comparasion) y realizar los metodos de recorrido Iterativo
     * de PostOrden y PreOrden
     * 
    */
    public class NodeArbol<T>
    {
        public T Data {  get; set; }
        public NodeArbol<T>? Left { get; set; }

        public NodeArbol<T>? Right { get; set; }

        public NodeArbol(T data)
        {
            Data = data;
        }
    }

    /*
     *  ArbolBinario<Estudiantes> arbol = new ArbolBinario<Estudiantes>(
     *   (a, b) => a.Id.CompareTo(b.Id);
     *  );
     * 
     */

    public class ArbolBinarioBusqueda<T> : IEnumerable<T> 
    {
        private NodeArbol<T>? Root {  get; set; }
        public int Count { get; private set; }
        public bool IsEmpty => Root == null;

        public Comparison<T> _comparation;

        public ArbolBinarioBusqueda(Comparison<T> comparation)
        {
            _comparation = comparation;
            Count = 0;
        }

        public bool Search(T data)
        {
            return SearchRecursive(Root, data);
        }

        private bool SearchRecursive(NodeArbol<T>? current, T data)
        {
            if (current == null)
            {
                return false;
            }

            int comparar = _comparation(data, current.Data);
            if (comparar == 0)
            {
                return true;
            }

            if (comparar < 0)
            {
                return SearchRecursive(current.Left, data);
            }

            return SearchRecursive(current.Right, data);
        }

        public void Insert(T data)
        {
            Root = InsertRecursive(Root, data);
            Count++;
        }

        private NodeArbol<T>? InsertRecursive(NodeArbol<T>? current, T data)
        {
            if (current == null)
            {
                NodeArbol<T> nodeArbol = new NodeArbol<T>(data);
                return nodeArbol;
            }
            int com = _comparation(data, current.Data);
            if (com <= 0)
            {
                current.Left =  InsertRecursive(current.Left, data);
            } else
            {
                current.Right = InsertRecursive(current.Right, data);
            }

            return current;
        }
        public Lista<T> PreOrder()
        {
            Lista<T> elements = new Lista<T>();
            PreOrderRecursive(Root, elements);
            return elements;
        }
        private void PreOrderRecursive(NodeArbol<T>? current, Lista<T> elements)
        {
            if (current == null) return;

            elements.Add(current.Data);
            //Console.Write(current.Data); // Raiz
            PreOrderRecursive(current.Left, elements);
            PreOrderRecursive(current.Right, elements);
        }

        

        public void PostOrder()
        {
            PostOrderRecursive(Root);
        }
        private void PostOrderRecursive(NodeArbol<T>? current)
        {
            if (current == null) return;

            PostOrderRecursive(current.Left);
            PostOrderRecursive(current.Right);
            Console.Write(current.Data); // Raiz
        }

        public Lista<T> PorNivel()
        {
            Lista<T> elements = new Lista<T>();
            if (!IsEmpty)
            {
                Cola<NodeArbol<T>> queue = new Cola<NodeArbol<T>>();
                queue.EnQueue(Root!);

                while (queue.Count > 0)
                {
                    NodeArbol<T> temp = queue.DeQueue();

                    if (temp.Left != null)
                    {
                        queue.EnQueue(temp.Left);
                    }

                    if (temp.Right != null)
                    {
                        queue.EnQueue(temp.Right);
                    }

                    elements.Add(temp.Data);
                }
            }
            return elements;
        }

        public string InOrder()
        {
            string result = "Elementos: [";
            InOrderRecursive(Root, ref result);

            return result;
        }
        private void InOrderRecursive(NodeArbol<T>? current, ref string result)
        {
            if (current == null) return;

            InOrderRecursive(current.Left, ref result);
            result += $"{current.Data}, "; // Raiz
            InOrderRecursive(current.Right, ref result);
        }

        public IEnumerator<T> GetEnumerator()
        {
            if (!IsEmpty)
            {
                Pila<NodeArbol<T>> stack = new Pila<NodeArbol<T>>();
                NodeArbol<T> temp = Root!;
                while (temp != null || stack.Count > 0)
                {
                    while(temp != null)
                    {
                        stack.Push(temp);
                        temp = temp.Left;
                    }

                    temp = stack.Pop();

                    yield return temp.Data;

                    temp = temp.Right;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
