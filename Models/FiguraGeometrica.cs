using System.Collections.Generic;

namespace App2_CalculadoraGeometrica.Models
{
    /// <summary>
    /// Clase base de toda figura geométrica. Define la ESTRUCTURA común
    /// (propiedades + métodos) que toda figura debe tener, y centraliza
    /// el constructor y el destructor compartidos por todas las figuras.
    /// </summary>
    public abstract class FiguraGeometrica
    {
        // Miembro de instancia: cada figura tiene su propio Id y nombre
        public int Id { get; }
        public string Nombre { get; protected set; }

        // Miembros de clase (static): compartidos por TODAS las figuras
        private static int contador = 0;
        public static List<string> Bitacora { get; } = new List<string>();

        // Constructor (protegido: solo las clases hijas pueden invocarlo)
        protected FiguraGeometrica(string nombre)
        {
            Id = ++contador;
            Nombre = nombre;
            Bitacora.Add($"[Constructor] {Nombre} #{Id} fue creada.");
        }

        // Destructor: se ejecuta cuando el recolector de basura libera el objeto
        ~FiguraGeometrica()
        {
            Bitacora.Add($"[Destructor]  {Nombre} #{Id} fue eliminada por el recolector de basura.");
        }

        // Métodos con valor de retorno (double) que cada figura hija implementa a su manera
        public abstract double CalcularArea();
        public abstract double CalcularPerimetro();

        // Método de clase (static)
        public static int ObtenerTotalCreadas() => contador;

        public override string ToString() => $"{Nombre} #{Id}";
    }
}
