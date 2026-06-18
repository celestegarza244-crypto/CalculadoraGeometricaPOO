using System;
using System.Collections.Generic;

namespace App2_CalculadoraGeometrica.Models
{
    /// <summary>
    /// Clase de servicio cuyos métodos son todos "static": se invocan sobre
    /// la CLASE (CalculadoraGeometrica.Metodo()), no sobre una instancia.
    /// </summary>
    public static class CalculadoraGeometrica
    {
        // ---- SOBRECARGA: mismo nombre, distinta cantidad de parámetros ----

        // Sobrecarga A: perímetro de un cuadrado (un solo lado)
        public static double CalcularPerimetroCuadrado(double lado)
        {
            return lado * 4;
        }

        // Sobrecarga B: perímetro de un rectángulo (base y altura)
        public static double CalcularPerimetroCuadrado(double baseRectangulo, double altura)
        {
            return 2 * (baseRectangulo + altura);
        }

        // Parámetros de SALIDA (out): calcula dos resultados en una sola llamada
        public static void AnalizarCirculo(double radio, out double area, out double perimetro)
        {
            area = Math.PI * radio * radio;
            perimetro = 2 * Math.PI * radio;
        }

        // Número VARIABLE de argumentos (params): suma el área de N figuras
        public static double SumarAreas(params FiguraGeometrica[] figuras)
        {
            double total = 0;
            foreach (var figura in figuras)
                total += figura.CalcularArea();
            return total;
        }

        // Valor de retorno tipo List<string>: genera un reporte de texto
        public static List<string> GenerarReporte(IEnumerable<FiguraGeometrica> figuras)
        {
            var reporte = new List<string>();
            foreach (var figura in figuras)
            {
                reporte.Add($"{figura} -> Área: {figura.CalcularArea():F2} | Perímetro: {figura.CalcularPerimetro():F2}");
            }
            return reporte;
        }
    }
}
