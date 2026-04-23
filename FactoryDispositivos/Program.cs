using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FactoryDispositivos
{
    // Producto abstracto
    public abstract class Dispositivo
    {
        public abstract string ObtenerTipo();
    }

    // Productos concretos
    public class Laptop : Dispositivo
    {
        public override string ObtenerTipo()
        {
            return "Laptop";
        }
    }

    public class Tablet : Dispositivo
    {
        public override string ObtenerTipo()
        {
            return "Tablet";
        }
    }

    public class Smartphone : Dispositivo
    {
        public override string ObtenerTipo()
        {
            return "Smartphone";
        }
    }

    // Factory abstracta
    public abstract class DispositivoFactory
    {
        public abstract Dispositivo CrearDispositivo();
    }

    // Factories concretas
    public class LaptopFactory : DispositivoFactory
    {
        public override Dispositivo CrearDispositivo()
        {
            return new Laptop();
        }
    }

    public class TabletFactory : DispositivoFactory
    {
        public override Dispositivo CrearDispositivo()
        {
            return new Tablet();
        }
    }

    public class SmartphoneFactory : DispositivoFactory
    {
        public override Dispositivo CrearDispositivo()
        {
            return new Smartphone();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Dispositivo> dispositivos = new List<Dispositivo>();
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== CREAR DISPOSITIVOS ===");
                Console.WriteLine("1. Laptop");
                Console.WriteLine("2. Tablet");
                Console.WriteLine("3. Smartphone");
                Console.WriteLine("4. Ver dispositivos creados");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                string opcion = Console.ReadLine();
                DispositivoFactory factory = null;

                switch (opcion)
                {
                    case "1":
                        factory = new LaptopFactory();
                        break;
                    case "2":
                        factory = new TabletFactory();
                        break;
                    case "3":
                        factory = new SmartphoneFactory();
                        break;
                    case "4":
                        Console.WriteLine("\n--- Dispositivos creados ---");
                        if (dispositivos.Count == 0)
                        {
                            Console.WriteLine("No hay dispositivos aún.");
                        }
                        else
                        {
                            for (int i = 0; i < dispositivos.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {dispositivos[i].ObtenerTipo()}");
                            }
                        }
                        Console.ReadKey();
                        continue;

                    case "0":
                        continuar = false;
                        continue;

                    default:
                        Console.WriteLine("Opción inválida");
                        Console.ReadKey();
                        continue;
                }

                // Crear dispositivo
                Dispositivo dispositivo = factory.CrearDispositivo();
                dispositivos.Add(dispositivo);

                Console.WriteLine($" Se creó un {dispositivo.ObtenerTipo()}");
                Console.ReadKey();
            }

            Console.WriteLine("\nPrograma finalizado.");
        }
    }
}