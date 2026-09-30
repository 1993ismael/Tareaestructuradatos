using System;
using System.Collections.Generic;
using System.Diagnostics;

class Vuelo
{
    public string Origen { get; set; }
    public string Destino { get; set; }
    public double Precio { get; set; }

    public Vuelo(string origen, string destino, double precio)
    {
        Origen = origen;
        Destino = destino;
        Precio = precio;
    }
}

class Program
{
    static void Main()
    {
        List<Vuelo> vuelos = new List<Vuelo>();

        // ========================================
        // REGISTRO DE VUELOS
        // ========================================

        vuelos.Add(new Vuelo("Loja", "Quito", 45));
        vuelos.Add(new Vuelo("Loja", "Cuenca", 35));
        vuelos.Add(new Vuelo("Loja", "Guayaquil", 60));
        vuelos.Add(new Vuelo("Quito", "Guayaquil", 40));
        vuelos.Add(new Vuelo("Quito", "Ambato", 25));
        vuelos.Add(new Vuelo("Cuenca", "Quito", 30));
        vuelos.Add(new Vuelo("Cuenca", "Guayaquil", 45));
        vuelos.Add(new Vuelo("Ambato", "Manta", 50));
        vuelos.Add(new Vuelo("Guayaquil", "Manta", 35));

        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("       SISTEMA DE VUELOS BARATOS");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("1. Mostrar todos los vuelos");
            Console.WriteLine("2. Consultar vuelos de una ciudad");
            Console.WriteLine("3. Buscar ruta más barata");
            Console.WriteLine("4. Mostrar estructura del grafo");
            Console.WriteLine("5. Salir");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = 0;
            }

            Console.Clear();

            switch (opcion)
            {
                case 1:
                    MostrarVuelos(vuelos);
                    break;

                case 2:
                    ConsultarCiudad(vuelos);
                    break;

                case 3:
                    BuscarRutaMasBarata(vuelos);
                    break;

                case 4:
                    MostrarGrafo(vuelos);
                    break;

                case 5:
                    Console.WriteLine("Gracias por utilizar el sistema.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            if (opcion != 5)
            {
                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 5);
    }

    // ========================================
    // MOSTRAR TODOS LOS VUELOS
    // ========================================

    static void MostrarVuelos(List<Vuelo> vuelos)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("          VUELOS REGISTRADOS");
        Console.WriteLine("========================================");
        Console.WriteLine();

        foreach (Vuelo vuelo in vuelos)
        {
            Console.WriteLine(
                $"{vuelo.Origen} -> {vuelo.Destino} : ${vuelo.Precio:F2}");
        }
    }

    // ========================================
    // CONSULTAR VUELOS DE UNA CIUDAD
    // ========================================

    static void ConsultarCiudad(List<Vuelo> vuelos)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       CONSULTAR VUELOS");
        Console.WriteLine("========================================");
        Console.WriteLine();

        Console.Write("Ingrese la ciudad de origen: ");
        string ciudad = Console.ReadLine() ?? "";

        bool encontrada = false;

        Console.WriteLine();
        Console.WriteLine("Vuelos disponibles desde " + ciudad + ":");
        Console.WriteLine();

        foreach (Vuelo vuelo in vuelos)
        {
            if (vuelo.Origen.Equals(
                ciudad,
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(
                    $"{vuelo.Origen} -> {vuelo.Destino} : ${vuelo.Precio:F2}");

                encontrada = true;
            }
        }

        if (!encontrada)
        {
            Console.WriteLine("No se encontraron vuelos desde esa ciudad.");
        }
    }

    // ========================================
    // BUSCAR RUTA MÁS BARATA
    // ALGORITMO DE DIJKSTRA
    // ========================================

    static void BuscarRutaMasBarata(List<Vuelo> vuelos)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       RUTA DE VUELO MÁS BARATA");
        Console.WriteLine("========================================");
        Console.WriteLine();

        Console.Write("Ingrese la ciudad de origen: ");
        string origen = Console.ReadLine() ?? "";

        Console.Write("Ingrese la ciudad de destino: ");
        string destino = Console.ReadLine() ?? "";

        Dictionary<string, List<(string destino, double precio)>> grafo =
            new Dictionary<string, List<(string destino, double precio)>>(
                StringComparer.OrdinalIgnoreCase);

        // Construcción del grafo
        foreach (Vuelo vuelo in vuelos)
        {
            if (!grafo.ContainsKey(vuelo.Origen))
            {
                grafo[vuelo.Origen] =
                    new List<(string, double)>();
            }

            if (!grafo.ContainsKey(vuelo.Destino))
            {
                grafo[vuelo.Destino] =
                    new List<(string, double)>();
            }

            grafo[vuelo.Origen].Add(
                (vuelo.Destino, vuelo.Precio));
        }

        Dictionary<string, double> distancias =
            new Dictionary<string, double>(
                StringComparer.OrdinalIgnoreCase);

        Dictionary<string, string> anteriores =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

        HashSet<string> visitados =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

        // Inicializar distancias
        foreach (string ciudad in grafo.Keys)
        {
            distancias[ciudad] = double.MaxValue;
        }

        if (!distancias.ContainsKey(origen) ||
            !distancias.ContainsKey(destino))
        {
            Console.WriteLine();
            Console.WriteLine(
                "La ciudad ingresada no existe en el sistema.");
            return;
        }

        distancias[origen] = 0;

        // Iniciar medición del tiempo
        Stopwatch cronometro = Stopwatch.StartNew();

        // Algoritmo de Dijkstra
        while (visitados.Count < grafo.Count)
        {
            string ciudadActual = "";
            double menorDistancia = double.MaxValue;

            foreach (var ciudad in distancias)
            {
                if (!visitados.Contains(ciudad.Key) &&
                    ciudad.Value < menorDistancia)
                {
                    menorDistancia = ciudad.Value;
                    ciudadActual = ciudad.Key;
                }
            }

            if (ciudadActual == "")
            {
                break;
            }

            visitados.Add(ciudadActual);

            foreach (var conexion in grafo[ciudadActual])
            {
                double nuevaDistancia =
                    distancias[ciudadActual] +
                    conexion.precio;

                if (nuevaDistancia <
                    distancias[conexion.destino])
                {
                    distancias[conexion.destino] =
                        nuevaDistancia;

                    anteriores[conexion.destino] =
                        ciudadActual;
                }
            }
        }

        cronometro.Stop();

        // Verificar si existe ruta
        if (distancias[destino] == double.MaxValue)
        {
            Console.WriteLine();
            Console.WriteLine(
                "No existe una ruta disponible.");
            return;
        }

        // Reconstruir la ruta
        List<string> ruta = new List<string>();

        string actual = destino;

        ruta.Add(actual);

        while (anteriores.ContainsKey(actual))
        {
            actual = anteriores[actual];
            ruta.Add(actual);
        }

        ruta.Reverse();

        // Mostrar resultado
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("             RESULTADO");
        Console.WriteLine("========================================");
        Console.WriteLine();

        Console.WriteLine("Origen: " + origen);
        Console.WriteLine("Destino: " + destino);
        Console.WriteLine();

        Console.WriteLine("Ruta más barata:");

        for (int i = 0; i < ruta.Count; i++)
        {
            Console.Write(ruta[i]);

            if (i < ruta.Count - 1)
            {
                Console.Write(" -> ");
            }
        }

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine(
            $"Costo total: ${distancias[destino]:F2}");

        Console.WriteLine(
            $"Tiempo de ejecución: {cronometro.Elapsed.TotalMilliseconds:F4} ms");
    }

    // ========================================
    // MOSTRAR ESTRUCTURA DEL GRAFO
    // ========================================

    static void MostrarGrafo(List<Vuelo> vuelos)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       ESTRUCTURA DEL GRAFO");
        Console.WriteLine("========================================");
        Console.WriteLine();

        HashSet<string> ciudades =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

        foreach (Vuelo vuelo in vuelos)
        {
            ciudades.Add(vuelo.Origen);
            ciudades.Add(vuelo.Destino);
        }

        foreach (string ciudad in ciudades)
        {
            Console.WriteLine(ciudad);

            foreach (Vuelo vuelo in vuelos)
            {
                if (vuelo.Origen.Equals(
                    ciudad,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(
                        $"  └── {vuelo.Destino} (${vuelo.Precio:F2})");
                }
            }

            Console.WriteLine();
        }
    }
}