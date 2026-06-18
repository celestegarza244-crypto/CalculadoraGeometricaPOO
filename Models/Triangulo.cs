using System;

namespace App2_CalculadoraGeometrica.Models
{
    public class Triangulo : FiguraGeometrica
    {
        public double LadoA { get; set; }
        public double LadoB { get; set; }
        public double LadoC { get; set; }

        public Triangulo(double ladoA, double ladoB, double ladoC) : base("Triángulo")
        {
            LadoA = ladoA;
            LadoB = ladoB;
            LadoC = ladoC;
        }

        public override double CalcularPerimetro() => LadoA + LadoB + LadoC;

        // Fórmula de Herón
        public override double CalcularArea()
        {
            double s = CalcularPerimetro() / 2;
            double valor = s * (s - LadoA) * (s - LadoB) * (s - LadoC);
            return valor > 0 ? Math.Sqrt(valor) : 0;
        }
    }
}
