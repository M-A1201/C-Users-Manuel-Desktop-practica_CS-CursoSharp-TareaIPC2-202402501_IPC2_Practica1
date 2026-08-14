using System;

namespace PracticaVeterinaria
{
    public class Gato : Mascota
    {
        public string Raza { get; set; }
        public bool EstaEsterilizado { get; set; }

        public Gato(string nombre, double peso, string sexo, int edad, string propietario, string raza, bool estaEsterilizado)
            : base(nombre, peso, sexo, edad, propietario)
        {
            Raza = raza;
            EstaEsterilizado = estaEsterilizado;
        }

        // Dosis ajustada al 90%
        public override double CalcularDosis(double dosisPorKg)
        {
            return (Peso * dosisPorKg) * 0.90;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Raza: {Raza} | Esterilizado: {(EstaEsterilizado ? "Sí" : "No")}");
        }
    }
}