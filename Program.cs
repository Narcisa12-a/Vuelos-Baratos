using System;
using System.Collections.Generic;
using System.Linq;
namespace EncuentroVuelosBaratos
{
    //Clase que representa un vuelo (arista del grafo)
    public class Vuelo
    {
        public string Origen { get; set; } //Ciudad de origen 
        public string Destino { get; set; } //Ciudad de destino
        public double Precio { get; set; } //Costo del vuelo
        //Constructor para inicializar un vuelo
        public Vuelo(string origen, string destino, double precio)
        {
            Origen = origen;
            Destino = destino;
            Precio = precio;
        }
    }
    //Clase que representa el grafo de vuelos
    public class GrafoVuelos
    {
        //Lista que contiene todos los vuelos (aristas)
        public List<Vuelo> Vuelos { get; } = new List<Vuelo>();
        //Metodo para agregar un vuelo al grafo
        public void AgregarVuelo(string origen, string destino, double precio)
        {
            Vuelos.Add(new Vuelo(origen, destino, precio));
        }
        //Algoritmo de Dijkstra para encontrar la ruta más barata emtre dos ciudades
        public double BuscarRutaMasBarata(string origen, string destino, out List<string> camino)
        {
            camino = new List<string>();
            //Obtener todas las ciudades (nodos) que aparecen en la lista de vuelos
            var nodos = Vuelos
                .SelectMany(v => new[] { v.Origen, v.Destino })
                .Distinct()
                .ToList();
            //Diccionarios para guardar distancias mínimas y predecesores
            var dist = new Dictionary<string, double>(); //Costo acumulado más barato hacia cada ciudad
            var previo = new Dictionary<string, string>(); //Para reconstruir el camino
            var visitado = new HashSet<string>(); //Nodos ya procesados
            //Inicializar todas las distancias en "infinito"
            foreach (var n in nodos)
                dist[n] = double.MaxValue;
            //Validar que existan origen y destino en la lista
            if (!dist.ContainsKey(origen) || !dist.ContainsKey(destino))
                return double.MaxValue;
            //La distancia al origen es 0 porque es el punto de partida
            dist[origen] = 0;
            //Bucle principal del algoritmo de Dijkstra
            while (visitado.Count < nodos.Count)
            {
                //Seleccionar el nodo no visitado con menor distancia
                var actual = dist
                    .Where(x => !visitado.Contains(x.Key))
                    .OrderBy(x => x.Value)
                    .FirstOrDefault();
                //Si ya no hay caminos posibles o llegamos al destino - terminamos
                if (actual.Value == double.MaxValue) break; //no hay más caminos
                if (actual.Key == destino) break;            //llegamos al destino
                //Marcar como visitado
                visitado.Add(actual.Key);
                //Recorrer los vuelos que salen desde este nodo (vecinos)
                foreach (var vuelo in Vuelos.Where(v => v.Origen == actual.Key))
                {
                    //Costo acumulado hasta este vecino
                    double nuevoCosto = dist[actual.Key] + vuelo.Precio;
                    //Si encontramos un costo menos, actualizamos
                    if (nuevoCosto < dist[vuelo.Destino])
                    {
                        dist[vuelo.Destino] = nuevoCosto;
                        previo[vuelo.Destino] = actual.Key; //Guardamos el "camino"
                    }
                }
            }
            //Si no se encontro ruta
            if (dist[destino] == double.MaxValue)
                return double.MaxValue;
            //Reconstruir el camino desde destino hacia atras usando el diccionario "previo"
            var temp = destino;
            while (temp != null)
            {
                camino.Insert(0, temp); //Insertamos al inicio para invertir el orden
                previo.TryGetValue(temp, out temp);
            }
            //Retornamos el costo total
            return dist[destino];
        }
        //Metodo para mostrar todos los vuelos disponibles
        public void ListarVuelos()
        {
            Console.WriteLine("\n--- LISTADO DE VUELOS ---");
            foreach (var v in Vuelos)
                Console.WriteLine($"{v.Origen} -> {v.Destino} : {v.Precio} USD");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE VUELOS BARATOS (CON ESCALAS) ===\n");
            //Crear grafo y agregar vuelos ficticios
            var grafo = new GrafoVuelos();
            grafo.AgregarVuelo("Quito", "Guayaquil", 100);
            grafo.AgregarVuelo("Quito", "Cuenca", 80);
            grafo.AgregarVuelo("Guayaquil", "Cuenca", 50);
            grafo.AgregarVuelo("Cuenca", "Loja", 60);
            grafo.AgregarVuelo("Guayaquil", "Loja", 90);
            grafo.AgregarVuelo("Loja", "Quito", 150);
            //Mostrar los vuelos disponibles
            grafo.ListarVuelos();
            //Solicitar origen y destino al usuario
            Console.Write("\nIngrese ciudad de origen: ");
            string origen = Console.ReadLine()?.Trim();
            Console.Write("Ingrese ciudad de destino: ");
            string destino = Console.ReadLine()?.Trim();
            //Validar entrada
            if (string.IsNullOrWhiteSpace(origen) || string.IsNullOrWhiteSpace(destino))
            {
                Console.WriteLine("\nDebe ingresar un origen y destino válidos.");
                return;
            }
            //Ejecutar el algoritmo de Dijkstra
            double costo = grafo.BuscarRutaMasBarata(origen, destino, out List<string> ruta);
            //Mostrar resultados
            if (costo == double.MaxValue)
            {
                Console.WriteLine($"\nNo existe una ruta desde {origen} hasta {destino}.");
            }
            else
            {
                Console.WriteLine($"\nRuta más barata de {origen} a {destino}:");
                Console.WriteLine($"   {string.Join(" -> ", ruta)}");
                Console.WriteLine($"Costo total: {costo} USD");
            }
            //Evitar que la consola se cierre automaticamente
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
