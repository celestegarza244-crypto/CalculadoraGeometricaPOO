using System;

namespace App2_CalculadoraGeometrica.Models
{
    public class Circulo : FiguraGeometrica
    {
        public double Radio { get; set; }

        // Constructor sobrecargado #1: sin parámetros, usa un radio por defecto
        public Circulo() : base("Círculo")
        {
            Radio = 1;
        }

        // Constructor sobrecargado #2: recibe el radio deseado
        public Circulo(double radio) : base("Círculo")
        {
            Radio = radio;
        }

        public override double CalcularArea() => Math.PI * Radio * Radio;

        public override double CalcularPerimetro() => 2 * Math.PI * Radio;

        // Parámetro por REFERENCIA: modifica el radio y devuelve el nuevo valor
        // a través de la misma variable que entrega el llamador.
        public void Escalar(ref double factor)
        {
            Radio *= factor;
            factor = Radio;
        }
    }
}
