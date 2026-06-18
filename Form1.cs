using System;
using System.Linq;
using System.Windows.Forms;
using App2_CalculadoraGeometrica.Models;

namespace App2_CalculadoraGeometrica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cboTipoFigura.SelectedIndex = 0;
            RefrescarLog();
        }

        private FiguraGeometrica? FiguraSeleccionada()
        {
            if (lstFiguras.SelectedItem is FiguraGeometrica f) return f;
            MessageBox.Show("Selecciona primero una figura de la lista.", "Aviso");
            return null;
        }

        private void RefrescarLog()
        {
            txtLog.Text = string.Join(Environment.NewLine, FiguraGeometrica.Bitacora);
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
            lblTotalCreadas.Text = $"Total de figuras creadas (histórico): {FiguraGeometrica.ObtenerTotalCreadas()}";
        }

        private double LeerLado(TextBox caja)
        {
            return double.TryParse(caja.Text, out double v) ? v : 0;
        }

        // ---------- Creación de figuras: constructores sobrecargados ----------
        private void btnCrearFigura_Click(object sender, EventArgs e)
        {
            FiguraGeometrica figura;
            switch (cboTipoFigura.SelectedItem?.ToString())
            {
                case "Círculo":
                    figura = string.IsNullOrWhiteSpace(txtLado1.Text)
                        ? new Circulo()                       // constructor sin parámetros
                        : new Circulo(LeerLado(txtLado1));     // constructor con radio
                    break;
                case "Rectángulo (cuadrado)":
                    figura = new Rectangulo(LeerLado(txtLado1)); // constructor con 1 parámetro
                    break;
                case "Rectángulo":
                    figura = new Rectangulo(LeerLado(txtLado1), LeerLado(txtLado2)); // 2 parámetros
                    break;
                default: // Triángulo
                    figura = new Triangulo(LeerLado(txtLado1), LeerLado(txtLado2), LeerLado(txtLado3));
                    break;
            }
            lstFiguras.Items.Add(figura);
            RefrescarLog();
        }

        private void btnCalcularArea_Click(object sender, EventArgs e)
        {
            var f = FiguraSeleccionada();
            if (f == null) return;
            double area = f.CalcularArea(); // valor de retorno (double)
            MessageBox.Show($"Área de {f}: {area:F2}");
        }

        private void btnCalcularPerimetro_Click(object sender, EventArgs e)
        {
            var f = FiguraSeleccionada();
            if (f == null) return;
            double perimetro = f.CalcularPerimetro();
            MessageBox.Show($"Perímetro de {f}: {perimetro:F2}");
        }

        // ---------- Sobrecarga de método estático ----------
        private void btnPerimetroEstatico_Click(object sender, EventArgs e)
        {
            double lado1 = LeerLado(txtLado1);
            double lado2 = LeerLado(txtLado2);
            double resultado = lado2 == 0
                ? CalculadoraGeometrica.CalcularPerimetroCuadrado(lado1)           // sobrecarga 1 parámetro
                : CalculadoraGeometrica.CalcularPerimetroCuadrado(lado1, lado2);   // sobrecarga 2 parámetros
            MessageBox.Show($"Perímetro calculado con CalculadoraGeometrica: {resultado:F2}");
        }

        // ---------- Parámetro "ref": escalar un círculo ----------
        private void btnEscalar_Click(object sender, EventArgs e)
        {
            var f = FiguraSeleccionada();
            if (f is not Circulo circulo)
            {
                MessageBox.Show("Selecciona un círculo de la lista para escalarlo.");
                return;
            }
            double factor = LeerLado(txtFactor);
            circulo.Escalar(ref factor); // modifica el radio y devuelve el nuevo valor por la misma variable
            MessageBox.Show($"Nuevo radio del círculo: {factor:F2}");
            int indice = lstFiguras.SelectedIndex;
            lstFiguras.Items[indice] = circulo; // refresca el texto mostrado en la lista
        }

        // ---------- Parámetros "out": calcula dos valores en una sola llamada ----------
        private void btnAnalizarCirculo_Click(object sender, EventArgs e)
        {
            double radio = LeerLado(txtLado1);
            CalculadoraGeometrica.AnalizarCirculo(radio, out double area, out double perimetro);
            MessageBox.Show($"Para radio = {radio}: Área = {area:F2} | Perímetro = {perimetro:F2}");
        }

        // ---------- "params": suma de áreas de todas las figuras creadas ----------
        private void btnSumarAreas_Click(object sender, EventArgs e)
        {
            var figuras = lstFiguras.Items.Cast<FiguraGeometrica>().ToArray();
            double total = CalculadoraGeometrica.SumarAreas(figuras); // params FiguraGeometrica[]
            MessageBox.Show($"Suma de áreas de {figuras.Length} figura(s): {total:F2}");
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            var figuras = lstFiguras.Items.Cast<FiguraGeometrica>();
            var reporte = CalculadoraGeometrica.GenerarReporte(figuras); // retorna List<string>
            MessageBox.Show(string.Join(Environment.NewLine, reporte), "Reporte de figuras");
        }

        private void btnEliminarFigura_Click(object sender, EventArgs e)
        {
            if (lstFiguras.SelectedIndex >= 0)
                lstFiguras.Items.RemoveAt(lstFiguras.SelectedIndex);
        }

        // ---------- Destructor: forzamos al recolector de basura a actuar ----------
        private void btnLiberarMemoria_Click(object sender, EventArgs e)
        {
            lstFiguras.ClearSelected();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            RefrescarLog();
        }

        private void cboTipoFigura_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? tipo = cboTipoFigura.SelectedItem?.ToString();
            lblLado1.Text = tipo == "Círculo" ? "Radio:" : "Lado 1 / Base:";
            txtLado2.Enabled = tipo == "Rectángulo" || tipo == "Triángulo";
            txtLado3.Enabled = tipo == "Triángulo";
        }
    }
}
