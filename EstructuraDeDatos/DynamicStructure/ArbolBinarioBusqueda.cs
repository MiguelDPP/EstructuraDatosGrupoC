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
    public class NodeArbol
    {
        public int Data {  get; set; }
        public NodeArbol? Left { get; set; }

        public NodeArbol? Right { get; set; }

        public NodeArbol(int data)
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

    public class ArbolBinarioBusqueda : IEnumerable<int>
    {
        private NodeArbol? Root {  get; set; }
        public int Count { get; private set; }
        public bool IsEmpty => Root == null;

        //public Comparison<int> _comparation;

        public ArbolBinarioBusqueda(/* Comparison<int> comparation*/)
        {
            // _comparation = comparation;
            Count = 0;
        }

        public bool Search(int data)
        {
            return SearchRecursive(Root, data);
        }

        private bool SearchRecursive(NodeArbol? current, int data)
        {
            if (current == null)
            {
                return false;
            }

            if (current.Data == data)
            {
                return true;
            }

            if (data < current.Data)
            {
                return SearchRecursive(current.Left, data);
            }

            return SearchRecursive(current.Right, data);
        }

        public void Insert(int data)
        {
            Root = InsertRecursive(Root, data);
            Count++;
        }

        private NodeArbol? InsertRecursive(NodeArbol? current, int data)
        {
            if (current == null)
            {
                NodeArbol nodeArbol = new NodeArbol(data);
                return nodeArbol;
            }

            if (data <= current.Data)
            {
                current.Left =  InsertRecursive(current.Left, data);
            } else
            {
                current.Right = InsertRecursive(current.Right, data);
            }

            return current;
        }
        public List<int> PreOrder()
        {
            List<int> elements = new List<int>();
            PreOrderRecursive(Root, elements);
            return elements;
        }
        private void PreOrderRecursive(NodeArbol? current, List<int> elements)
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
        private void PostOrderRecursive(NodeArbol? current)
        {
            if (current == null) return;

            PostOrderRecursive(current.Left);
            PostOrderRecursive(current.Right);
            Console.Write(current.Data); // Raiz
        }

        public Lista<int> PorNivel()
        {
            Lista<int> elements = new Lista<int>();
            if (!IsEmpty)
            {
                Cola<NodeArbol> queue = new Cola<NodeArbol>();
                queue.EnQueue(Root!);

                while (queue.Count > 0)
                {
                    NodeArbol temp = queue.DeQueue();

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
        private void InOrderRecursive(NodeArbol? current, ref string result)
        {
            if (current == null) return;

            InOrderRecursive(current.Left, ref result);
            result += $"{current.Data}, "; // Raiz
            InOrderRecursive(current.Right, ref result);
        }

        public IEnumerator<int> GetEnumerator()
        {
            if (!IsEmpty)
            {
                Pila<NodeArbol> stack = new Pila<NodeArbol>();
                NodeArbol temp = Root!;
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
