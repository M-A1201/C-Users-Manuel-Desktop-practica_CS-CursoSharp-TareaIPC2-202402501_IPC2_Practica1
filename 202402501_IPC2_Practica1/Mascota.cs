using System;

namespace PracticaVeterinaria
{
    // Clase Base Abstracta (No se puede instanciar directamente Mascota, solo sus hijas)
    public abstract class Mascota
    {
        // Atributos Encapsulados (privados o protegidos)
        public string Nombre { get; set; }
        public double Peso { get; set; }
        public string Sexo { get; set; }
        public int Edad { get; set; }
        public string Propietario { get; set; }
        public string CodigoUnico { get; private set; }
        public bool EstadoPaciente { get; set; } // true: Enfermo, false: Sano

        // Constructor de la clase base
        public Mascota(string nombre, double peso, string sexo, int edad, string propietario)
        {
            Nombre = nombre;
            Peso = peso;
            Sexo = sexo;
            Edad = edad;
            Propietario = propietario;
            CodigoUnico = GenerarCodigoUnico();
            EstadoPaciente = true; // Inicia enfermo por defecto
        }

        // Generador de código único de 8 caracteres
        private string GenerarCodigoUnico()
        {
            return Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }

        // Método Polimórfico (Abstracto para que cada animal aplique su regla)
        public abstract double CalcularDosis(double dosisPorKg);

        // Método para mostrar información general
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"\n--- FICHA DEL PACIENTE [{CodigoUnico}] ---");
            Console.WriteLine($"Nombre: {Nombre} | Especie: {GetType().Name}");
            Console.WriteLine($"Peso: {Peso} kg | Edad: {Edad} años | Sexo: {Sexo}");
            Console.WriteLine($"Propietario: {Propietario}");
            Console.WriteLine($"Estado: {(EstadoPaciente ? "Enfermo" : "Sano/Recuperado")}");
        }
    }
}