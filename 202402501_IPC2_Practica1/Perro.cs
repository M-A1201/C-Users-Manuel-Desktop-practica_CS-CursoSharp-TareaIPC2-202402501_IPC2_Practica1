using System;

namespace PracticaVeterinaria
{
    // La palabra ':' indica que Perro hereda de Mascota
    public class Perro : Mascota
    {
        public string Raza { get; set; }
        public double Tamano { get; set; }

        // Constructor llamando a la clase base (base)
        public Perro(string nombre, double peso, string sexo, int edad, string propietario, string raza, double tamano) 
            : base(nombre, peso, sexo, edad, propietario)
        {
            Raza = raza;
            Tamano = tamano;
        }

        // Implementación de la dosis (100% de la dosis base)
        public override double CalcularDosis(double dosisPorKg)
        {
            return Peso * dosisPorKg; // 100%
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Raza: {Raza} | Tamaño: {Tamano} cm");
        }
    }
}