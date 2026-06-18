namespace App2_CalculadoraGeometrica
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTipoFigura = new System.Windows.Forms.Label();
            this.cboTipoFigura = new System.Windows.Forms.ComboBox();
            this.lblLado1 = new System.Windows.Forms.Label();
            this.txtLado1 = new System.Windows.Forms.TextBox();
            this.lblLado2 = new System.Windows.Forms.Label();
            this.txtLado2 = new System.Windows.Forms.TextBox();
            this.lblLado3 = new System.Windows.Forms.Label();
            this.txtLado3 = new System.Windows.Forms.TextBox();
            this.btnCrearFigura = new System.Windows.Forms.Button();
            this.lblListaFiguras = new System.Windows.Forms.Label();
            this.lstFiguras = new System.Windows.Forms.ListBox();
            this.grpOperaciones = new System.Windows.Forms.GroupBox();
            this.btnLiberarMemoria = new System.Windows.Forms.Button();
            this.btnEliminarFigura = new System.Windows.Forms.Button();
            this.btnReporte = new System.Windows.Forms.Button();
            this.btnSumarAreas = new System.Windows.Forms.Button();
            this.btnAnalizarCirculo = new System.Windows.Forms.Button();
            this.btnEscalar = new System.Windows.Forms.Button();
            this.txtFactor = new System.Windows.Forms.TextBox();
            this.lblFactor = new System.Windows.Forms.Label();
            this.btnPerimetroEstatico = new System.Windows.Forms.Button();
            this.btnCalcularPerimetro = new System.Windows.Forms.Button();
            this.btnCalcularArea = new System.Windows.Forms.Button();
            this.lblLog = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.lblTotalCreadas = new System.Windows.Forms.Label();
            this.grpOperaciones.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTipoFigura
            //
            this.lblTipoFigura.AutoSize = true;
            this.lblTipoFigura.Location = new System.Drawing.Point(10, 15);
            this.lblTipoFigura.Name = "lblTipoFigura";
            this.lblTipoFigura.Size = new System.Drawing.Size(110, 20);
            this.lblTipoFigura.Text = "Tipo de figura:";
            //
            // cboTipoFigura
            //
            this.cboTipoFigura.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoFigura.FormattingEnabled = true;
            this.cboTipoFigura.Items.AddRange(new object[] {
            "Círculo",
            "Rectángulo (cuadrado)",
            "Rectángulo",
            "Triángulo"});
            this.cboTipoFigura.Location = new System.Drawing.Point(130, 12);
            this.cboTipoFigura.Name = "cboTipoFigura";
            this.cboTipoFigura.Size = new System.Drawing.Size(200, 23);
            this.cboTipoFigura.SelectedIndexChanged += new System.EventHandler(this.cboTipoFigura_SelectedIndexChanged);
            //
            // lblLado1
            //
            this.lblLado1.AutoSize = true;
            this.lblLado1.Location = new System.Drawing.Point(345, 15);
            this.lblLado1.Name = "lblLado1";
            this.lblLado1.Size = new System.Drawing.Size(105, 20);
            this.lblLado1.Text = "Radio:";
            //
            // txtLado1
            //
            this.txtLado1.Location = new System.Drawing.Point(465, 12);
            this.txtLado1.Name = "txtLado1";
            this.txtLado1.Size = new System.Drawing.Size(80, 23);
            //
            // lblLado2
            //
            this.lblLado2.AutoSize = true;
            this.lblLado2.Location = new System.Drawing.Point(560, 15);
            this.lblLado2.Name = "lblLado2";
            this.lblLado2.Size = new System.Drawing.Size(60, 20);
            this.lblLado2.Text = "Lado 2:";
            //
            // txtLado2
            //
            this.txtLado2.Location = new System.Drawing.Point(625, 12);
            this.txtLado2.Name = "txtLado2";
            this.txtLado2.Size = new System.Drawing.Size(80, 23);
            //
            // lblLado3
            //
            this.lblLado3.AutoSize = true;
            this.lblLado3.Location = new System.Drawing.Point(715, 15);
            this.lblLado3.Name = "lblLado3";
            this.lblLado3.Size = new System.Drawing.Size(60, 20);
            this.lblLado3.Text = "Lado 3:";
            //
            // txtLado3
            //
            this.txtLado3.Location = new System.Drawing.Point(780, 12);
            this.txtLado3.Name = "txtLado3";
            this.txtLado3.Size = new System.Drawing.Size(80, 23);
            //
            // btnCrearFigura
            //
            this.btnCrearFigura.Location = new System.Drawing.Point(10, 45);
            this.btnCrearFigura.Name = "btnCrearFigura";
            this.btnCrearFigura.Size = new System.Drawing.Size(390, 30);
            this.btnCrearFigura.Text = "Crear figura (invoca el constructor correspondiente)";
            this.btnCrearFigura.UseVisualStyleBackColor = true;
            this.btnCrearFigura.Click += new System.EventHandler(this.btnCrearFigura_Click);
            //
            // lblListaFiguras
            //
            this.lblListaFiguras.AutoSize = true;
            this.lblListaFiguras.Location = new System.Drawing.Point(10, 85);
            this.lblListaFiguras.Name = "lblListaFiguras";
            this.lblListaFiguras.Size = new System.Drawing.Size(140, 20);
            this.lblListaFiguras.Text = "Figuras creadas:";
            //
            // lstFiguras
            //
            this.lstFiguras.FormattingEnabled = true;
            this.lstFiguras.Location = new System.Drawing.Point(10, 105);
            this.lstFiguras.Name = "lstFiguras";
            this.lstFiguras.Size = new System.Drawing.Size(390, 319);
            //
            // grpOperaciones
            //
            this.grpOperaciones.Controls.Add(this.btnCalcularArea);
            this.grpOperaciones.Controls.Add(this.btnCalcularPerimetro);
            this.grpOperaciones.Controls.Add(this.btnPerimetroEstatico);
            this.grpOperaciones.Controls.Add(this.lblFactor);
            this.grpOperaciones.Controls.Add(this.txtFactor);
            this.grpOperaciones.Controls.Add(this.btnEscalar);
            this.grpOperaciones.Controls.Add(this.btnAnalizarCirculo);
            this.grpOperaciones.Controls.Add(this.btnSumarAreas);
            this.grpOperaciones.Controls.Add(this.btnReporte);
            this.grpOperaciones.Controls.Add(this.btnEliminarFigura);
            this.grpOperaciones.Controls.Add(this.btnLiberarMemoria);
            this.grpOperaciones.Location = new System.Drawing.Point(410, 85);
            this.grpOperaciones.Name = "grpOperaciones";
            this.grpOperaciones.Size = new System.Drawing.Size(560, 340);
            this.grpOperaciones.Text = "Operaciones sobre la figura seleccionada";
            //
            // btnCalcularArea
            //
            this.btnCalcularArea.Location = new System.Drawing.Point(10, 25);
            this.btnCalcularArea.Name = "btnCalcularArea";
            this.btnCalcularArea.Size = new System.Drawing.Size(260, 28);
            this.btnCalcularArea.Text = "Calcular área (retorno double)";
            this.btnCalcularArea.UseVisualStyleBackColor = true;
            this.btnCalcularArea.Click += new System.EventHandler(this.btnCalcularArea_Click);
            //
            // btnCalcularPerimetro
            //
            this.btnCalcularPerimetro.Location = new System.Drawing.Point(280, 25);
            this.btnCalcularPerimetro.Name = "btnCalcularPerimetro";
            this.btnCalcularPerimetro.Size = new System.Drawing.Size(260, 28);
            this.btnCalcularPerimetro.Text = "Calcular perímetro";
            this.btnCalcularPerimetro.UseVisualStyleBackColor = true;
            this.btnCalcularPerimetro.Click += new System.EventHandler(this.btnCalcularPerimetro_Click);
            //
            // btnPerimetroEstatico
            //
            this.btnPerimetroEstatico.Location = new System.Drawing.Point(10, 60);
            this.btnPerimetroEstatico.Name = "btnPerimetroEstatico";
            this.btnPerimetroEstatico.Size = new System.Drawing.Size(530, 28);
            this.btnPerimetroEstatico.Text = "Perímetro estático con Lado 1 / Lado 2 (sobrecarga static)";
            this.btnPerimetroEstatico.UseVisualStyleBackColor = true;
            this.btnPerimetroEstatico.Click += new System.EventHandler(this.btnPerimetroEstatico_Click);
            //
            // lblFactor
            //
            this.lblFactor.AutoSize = true;
            this.lblFactor.Location = new System.Drawing.Point(10, 98);
            this.lblFactor.Name = "lblFactor";
            this.lblFactor.Size = new System.Drawing.Size(120, 20);
            this.lblFactor.Text = "Factor de escala:";
            //
            // txtFactor
            //
            this.txtFactor.Location = new System.Drawing.Point(140, 95);
            this.txtFactor.Name = "txtFactor";
            this.txtFactor.Size = new System.Drawing.Size(60, 23);
            //
            // btnEscalar
            //
            this.btnEscalar.Location = new System.Drawing.Point(210, 94);
            this.btnEscalar.Name = "btnEscalar";
            this.btnEscalar.Size = new System.Drawing.Size(330, 25);
            this.btnEscalar.Text = "Escalar círculo seleccionado (parámetro ref)";
            this.btnEscalar.UseVisualStyleBackColor = true;
            this.btnEscalar.Click += new System.EventHandler(this.btnEscalar_Click);
            //
            // btnAnalizarCirculo
            //
            this.btnAnalizarCirculo.Location = new System.Drawing.Point(10, 128);
            this.btnAnalizarCirculo.Name = "btnAnalizarCirculo";
            this.btnAnalizarCirculo.Size = new System.Drawing.Size(530, 28);
            this.btnAnalizarCirculo.Text = "Analizar círculo con Lado 1 como radio (parámetros out)";
            this.btnAnalizarCirculo.UseVisualStyleBackColor = true;
            this.btnAnalizarCirculo.Click += new System.EventHandler(this.btnAnalizarCirculo_Click);
            //
            // btnSumarAreas
            //
            this.btnSumarAreas.Location = new System.Drawing.Point(10, 163);
            this.btnSumarAreas.Name = "btnSumarAreas";
            this.btnSumarAreas.Size = new System.Drawing.Size(260, 28);
            this.btnSumarAreas.Text = "Sumar áreas de todas (params)";
            this.btnSumarAreas.UseVisualStyleBackColor = true;
            this.btnSumarAreas.Click += new System.EventHandler(this.btnSumarAreas_Click);
            //
            // btnReporte
            //
            this.btnReporte.Location = new System.Drawing.Point(280, 163);
            this.btnReporte.Name = "btnReporte";
            this.btnReporte.Size = new System.Drawing.Size(260, 28);
            this.btnReporte.Text = "Generar reporte (retorna List<string>)";
            this.btnReporte.UseVisualStyleBackColor = true;
            this.btnReporte.Click += new System.EventHandler(this.btnReporte_Click);
            //
            // btnEliminarFigura
            //
            this.btnEliminarFigura.Location = new System.Drawing.Point(10, 198);
            this.btnEliminarFigura.Name = "btnEliminarFigura";
            this.btnEliminarFigura.Size = new System.Drawing.Size(260, 28);
            this.btnEliminarFigura.Text = "Eliminar figura seleccionada";
            this.btnEliminarFigura.UseVisualStyleBackColor = true;
            this.btnEliminarFigura.Click += new System.EventHandler(this.btnEliminarFigura_Click);
            //
            // btnLiberarMemoria
            //
            this.btnLiberarMemoria.Location = new System.Drawing.Point(280, 198);
            this.btnLiberarMemoria.Name = "btnLiberarMemoria";
            this.btnLiberarMemoria.Size = new System.Drawing.Size(260, 28);
            this.btnLiberarMemoria.Text = "Forzar GC (ver destructor)";
            this.btnLiberarMemoria.UseVisualStyleBackColor = true;
            this.btnLiberarMemoria.Click += new System.EventHandler(this.btnLiberarMemoria_Click);
            //
            // lblLog
            //
            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(10, 435);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(320, 20);
            this.lblLog.Text = "Bitácora (constructores / destructores):";
            //
            // txtLog
            //
            this.txtLog.Location = new System.Drawing.Point(10, 455);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(960, 230);
            //
            // lblTotalCreadas
            //
            this.lblTotalCreadas.AutoSize = true;
            this.lblTotalCreadas.Location = new System.Drawing.Point(10, 695);
            this.lblTotalCreadas.Name = "lblTotalCreadas";
            this.lblTotalCreadas.Size = new System.Drawing.Size(350, 20);
            this.lblTotalCreadas.Text = "Total de figuras creadas (histórico): 0";
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(1000, 730);
            this.Controls.Add(this.lblTipoFigura);
            this.Controls.Add(this.cboTipoFigura);
            this.Controls.Add(this.lblLado1);
            this.Controls.Add(this.txtLado1);
            this.Controls.Add(this.lblLado2);
            this.Controls.Add(this.txtLado2);
            this.Controls.Add(this.lblLado3);
            this.Controls.Add(this.txtLado3);
            this.Controls.Add(this.btnCrearFigura);
            this.Controls.Add(this.lblListaFiguras);
            this.Controls.Add(this.lstFiguras);
            this.Controls.Add(this.grpOperaciones);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.lblTotalCreadas);
            this.Name = "Form1";
            this.Text = "App2 - Calculadora Geométrica: Métodos, Constructores y Destructores en C#";
            this.grpOperaciones.ResumeLayout(false);
            this.grpOperaciones.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTipoFigura;
        private System.Windows.Forms.ComboBox cboTipoFigura;
        private System.Windows.Forms.Label lblLado1;
        private System.Windows.Forms.TextBox txtLado1;
        private System.Windows.Forms.Label lblLado2;
        private System.Windows.Forms.TextBox txtLado2;
        private System.Windows.Forms.Label lblLado3;
        private System.Windows.Forms.TextBox txtLado3;
        private System.Windows.Forms.Button btnCrearFigura;
        private System.Windows.Forms.Label lblListaFiguras;
        private System.Windows.Forms.ListBox lstFiguras;
        private System.Windows.Forms.GroupBox grpOperaciones;
        private System.Windows.Forms.Button btnCalcularArea;
        private System.Windows.Forms.Button btnCalcularPerimetro;
        private System.Windows.Forms.Button btnPerimetroEstatico;
        private System.Windows.Forms.Label lblFactor;
        private System.Windows.Forms.TextBox txtFactor;
        private System.Windows.Forms.Button btnEscalar;
        private System.Windows.Forms.Button btnAnalizarCirculo;
        private System.Windows.Forms.Button btnSumarAreas;
        private System.Windows.Forms.Button btnReporte;
        private System.Windows.Forms.Button btnEliminarFigura;
        private System.Windows.Forms.Button btnLiberarMemoria;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label lblTotalCreadas;
    }
}
