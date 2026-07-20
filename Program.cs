using System;
using System.Collections.Generic;

namespace ColaAtraccion
{
    class Persona
    {
        public string Nombre { get; set; }
        public int Asiento { get; set; }

        public Persona(string nombre, int asiento)
        {
            Nombre = nombre;
            Asiento = asiento;
        }
    }

    class Atraccion
    {
        private Queue<Persona> cola = new Queue<Persona>();
        private int capacidad = 30;
        private int asientoActual = 1;

        public void AgregarPersona(string nombre)
        {
            if (cola.Count < capacidad)
            {
                Persona nueva = new Persona(nombre, asientoActual);
                cola.Enqueue(nueva);
                Console.WriteLine($"Persona agregada: {nombre} | Asiento asignado: {asientoActual}");
                asientoActual++;
            }
            else
            {
                Console.WriteLine("❌ La cola está llena. Todos los asientos han sido vendidos.");
            }
        }

        public void AtenderPersona()
        {
            if (cola.Count > 0)
            {
                Persona p = cola.Dequeue();
                Console.WriteLine($"🎢 Sube a la atracción: {p.Nombre} (Asiento {p.Asiento})");
            }
            else
            {
                Console.WriteLine("⚠️ No hay personas en la cola.");
            }
        }

        public void MostrarCola()
        {
            Console.WriteLine("\n📋 PERSONAS EN LA COLA:");
            if (cola.Count == 0)
            {
                Console.WriteLine("No hay personas esperando.");
                return;
            }

            foreach (var persona in cola)
            {
                Console.WriteLine($"Nombre: {persona.Nombre} | Asiento: {persona.Asiento}");
            }

            Console.WriteLine($"\nTotal en cola: {cola.Count}");
        }

        public void VerSiguiente()
        {
            if (cola.Count > 0)
            {
                Persona p = cola.Peek();
                Console.WriteLine($"➡️ Siguiente en subir: {p.Nombre} (Asiento {p.Asiento})");
            }
            else
            {
                Console.WriteLine("No hay personas en espera.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Atraccion atraccion = new Atraccion();
            int opcion;

            do
            {
                Console.WriteLine("\n===== MENÚ =====");
                Console.WriteLine("1. Agregar persona");
                Console.WriteLine("2. Atender persona");
                Console.WriteLine("3. Mostrar cola");
                Console.WriteLine("4. Ver siguiente");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese nombre: ");
                        string nombre = Console.ReadLine();
                        atraccion.AgregarPersona(nombre);
                        break;

                    case 2:
                        atraccion.AtenderPersona();
                        break;

                    case 3:
                        atraccion.MostrarCola();
                        break;

                    case 4:
                        atraccion.VerSiguiente();
                        break;
                }

            } while (opcion != 0);
        }
    }
}