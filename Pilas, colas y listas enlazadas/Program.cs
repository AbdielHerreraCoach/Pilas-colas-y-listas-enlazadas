using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // ================= PILA =================
        Stack<int> pila = new Stack<int>();
        pila.Push(10);
        pila.Push(20);
        pila.Push(30);

        Console.WriteLine("PILA - Estado inicial:");
        MostrarPila(pila);

        pila.Pop();

        Console.WriteLine("PILA - Después de Pop:");
        MostrarPila(pila);

        // ================= COLA =================
        Queue<int> cola = new Queue<int>();
        cola.Enqueue(1);
        cola.Enqueue(2);
        cola.Enqueue(3);

        Console.WriteLine("\nCOLA - Estado inicial:");
        MostrarCola(cola);

        cola.Dequeue();

        Console.WriteLine("COLA - Después de Dequeue:");
        MostrarCola(cola);

        // ================= LISTA ENLAZADA =================
        LinkedList<int> lista = new LinkedList<int>();
        lista.AddLast(100);
        lista.AddLast(200);
        lista.AddFirst(50);

        Console.WriteLine("\nLISTA ENLAZADA:");
        foreach (int dato in lista)
            Console.WriteLine(dato);

        Console.ReadKey();
    }

    static void MostrarPila(Stack<int> pila)
    {
        foreach (int elemento in pila)
            Console.WriteLine(elemento);
    }

    static void MostrarCola(Queue<int> cola)
    {
        foreach (int elemento in cola)
            Console.WriteLine(elemento);
    }
}
