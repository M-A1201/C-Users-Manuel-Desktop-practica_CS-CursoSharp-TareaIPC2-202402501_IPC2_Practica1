using System;
using System.Collections.Generic;

namespace PracticaVeterinaria
{
    class Program
    {
        // Lista dinámica para guardar todos los objetos creados
        static List<Mascota> listaMascotas = new List<Mascota>();

        static void Main(string[] args)
        {
            int opcion = 0;

            while (opcion != 5)
            {
                Console.WriteLine("\n=== MENÚ VETERINARIA ===");
                Console.WriteLine("1. Calcular dosis para mascota");
                Console.WriteLine("2. Estado del paciente/mascota");
                Console.WriteLine("3. Información general de pacientes");
                Console.WriteLine("4. Registrar nueva mascota");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opción: ");
                
                if (!int.TryParse(Console.ReadLine(), out opcion)) continue;

                switch (opcion)
                {
                    case 1:
                        CalcularDosisMenu();
                        break;
                    case 2:
                        CambiarEstadoMenu();
                        break;
                    case 3:
                        MostrarPacientesMenu();
                        break;
                    case 4:
                        RegistrarMascota();
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                }
            }
        }

        // EJEMPLO DE CÓMO CREAR UN OBJETO EN EL MÉTODO DE REGISTRO
        static void RegistrarMascota()
{
    Console.WriteLine("\n--- REGISTRAR MASCOTA ---");
    Console.Write("Nombre: "); string nombre = Console.ReadLine();
    Console.Write("Peso (kg): "); double peso = double.Parse(Console.ReadLine());
    Console.Write("Sexo: "); string sexo = Console.ReadLine();
    Console.Write("Edad: "); int edad = int.Parse(Console.ReadLine());
    Console.Write("Propietario: "); string propietario = Console.ReadLine();

    Console.WriteLine("\nSeleccione la especie: ");
    Console.WriteLine("1. Perro | 2. Gato | 3. Ave | 4. Tortuga");
    Console.Write("Opción: ");
    int tipo = int.Parse(Console.ReadLine());

    Mascota nuevaMascota = null;

    switch (tipo)
    {
        case 1:
            Console.Write("Raza: "); string razaP = Console.ReadLine();
            Console.Write("Tamaño (cm): "); double tamano = double.Parse(Console.ReadLine());
            nuevaMascota = new Perro(nombre, peso, sexo, edad, propietario, razaP, tamano);
            break;

        case 2:
            Console.Write("Raza: "); string razaG = Console.ReadLine();
            Console.Write("¿Está esterilizado? (s/n): "); bool esterilizado = Console.ReadLine().ToLower() == "s";
            nuevaMascota = new Gato(nombre, peso, sexo, edad, propietario, razaG, esterilizado);
            break;

        case 3:
            Console.Write("Envergadura de alas (cm): "); double alas = double.Parse(Console.ReadLine());
            Console.Write("¿Puede volar? (s/n): "); bool vuela = Console.ReadLine().ToLower() == "s";
            nuevaMascota = new Ave(nombre, peso, sexo, edad, propietario, alas, vuela);
            break;

        case 4:
            Console.Write("Tipo de caparazón: "); string caparazon = Console.ReadLine();
            Console.Write("¿Es acuática? (s/n): "); bool acuatica = Console.ReadLine().ToLower() == "s";
            nuevaMascota = new Tortuga(nombre, peso, sexo, edad, propietario, caparazon, acuatica);
            break;

        default:
            Console.WriteLine("Especie no válida.");
            return;
    }

    if (nuevaMascota != null)
    {
        listaMascotas.Add(nuevaMascota);
        Console.WriteLine($"\n¡Mascota registrada exitosamente con el código: {nuevaMascota.CodigoUnico}!");
    }
}

        static void MostrarPacientesMenu()
        {
            if (listaMascotas.Count == 0)
            {
                Console.WriteLine("\nNo hay pacientes registrados.");
                return;
            }

            foreach (var m in listaMascotas)
            {
                m.MostrarInformacion(); // Polimorfismo en acción
            }
        }

        static void CalcularDosisMenu()
        {
            Console.Write("\nIngrese el código único de la mascota: ");
            string cod = Console.ReadLine();
            Mascota m = listaMascotas.Find(x => x.CodigoUnico == cod);

            if (m != null)
            {
                Console.Write("Ingrese mg/kg base de medicamento: ");
                double mg = double.Parse(Console.ReadLine());
                double dosisFinal = m.CalcularDosis(mg);
                Console.WriteLine($"La dosis calculada para {m.Nombre} es: {dosisFinal} mg");
            }
            else
            {
                Console.WriteLine("Mascota no encontrada.");
            }
        }

        static void CambiarEstadoMenu()
        {
            Console.Write("\nIngrese el código único de la mascota: ");
            string cod = Console.ReadLine();
            Mascota m = listaMascotas.Find(x => x.CodigoUnico == cod);

            if (m != null)
            {
                m.EstadoPaciente = !m.EstadoPaciente; // Alterna entre sano/enfermo
                Console.WriteLine($"Estado actualizado. Ahora está: {(m.EstadoPaciente ? "Enfermo" : "Sano")}");
            }
            else
            {
                Console.WriteLine("Mascota no encontrada.");
            }
        }
    }
}