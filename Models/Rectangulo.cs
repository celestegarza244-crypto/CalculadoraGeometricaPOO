namespace App2_CalculadoraGeometrica.Models
{
    public class Rectangulo : FiguraGeometrica
    {
        public double Base { get; set; }
        public double Altura { get; set; }

        // Constructor sobrecargado #1: un solo lado -> se comporta como cuadrado
        public Rectangulo(double lado) : base("Rectángulo")
        {
            Base = lado;
            Altura = lado;
        }

        // Constructor sobrecargado #2: base y altura distintas -> rectángulo general
        public Rectangulo(double baseRectangulo, double altura) : base("Rectángulo")
        {
            Base = baseRectangulo;
            Altura = altura;
        }

        public override double CalcularArea() => Base * Altura;

        public override double CalcularPerimetro() => 2 * (Base + Altura);
    }
}
