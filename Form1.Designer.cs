namespace BibliotecaApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblEstudiante = new Label();
            lblTitulo = new Label();
            lblCodigo = new Label();
            lblFecha = new Label();
            lblDias = new Label();
            lblFechaLimite = new Label();
            lblDevuelto = new Label();
            txtEstudiante = new TextBox();
            txtTitulo = new TextBox();
            txtCodigo = new TextBox();
            txtFecha = new TextBox();
            txtDias = new TextBox();
            txtDevuelto = new TextBox();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnSalir = new Button();
            dtpPrestamo = new DateTimePicker();
            dtpDevolucion = new DateTimePicker();
            errorProvider1 = new ErrorProvider(components);
            lblResultadoMora = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(23, 26);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(78, 20);
            lblEstudiante.TabIndex = 0;
            lblEstudiante.Text = "Estudiante";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(23, 111);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(47, 20);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Titulo";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(307, 39);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(58, 20);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Codigo";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(307, 115);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(47, 20);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha";
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(567, 111);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(38, 20);
            lblDias.TabIndex = 4;
            lblDias.Text = "Dias";
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Location = new Point(23, 201);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Size = new Size(92, 20);
            lblFechaLimite.TabIndex = 5;
            lblFechaLimite.Text = "Fecha Limite";
            // 
            // lblDevuelto
            // 
            lblDevuelto.AutoSize = true;
            lblDevuelto.Location = new Point(23, 264);
            lblDevuelto.Name = "lblDevuelto";
            lblDevuelto.Size = new Size(69, 20);
            lblDevuelto.TabIndex = 6;
            lblDevuelto.Text = "Devuelto";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(102, 23);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(125, 27);
            txtEstudiante.TabIndex = 7;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(102, 108);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(125, 27);
            txtTitulo.TabIndex = 8;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(390, 36);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 9;
            // 
            // txtFecha
            // 
            txtFecha.Location = new Point(390, 108);
            txtFecha.Name = "txtFecha";
            txtFecha.Size = new Size(125, 27);
            txtFecha.TabIndex = 10;
            // 
            // txtDias
            // 
            txtDias.Location = new Point(663, 111);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(125, 27);
            txtDias.TabIndex = 11;
            // 
            // txtDevuelto
            // 
            txtDevuelto.Location = new Point(139, 264);
            txtDevuelto.Name = "txtDevuelto";
            txtDevuelto.Size = new Size(125, 27);
            txtDevuelto.TabIndex = 12;
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(23, 398);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(94, 29);
            btnPrestar.TabIndex = 13;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(386, 398);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(94, 29);
            btnDevolver.TabIndex = 14;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(677, 398);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 15;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // dtpPrestamo
            // 
            dtpPrestamo.Location = new Point(217, 197);
            dtpPrestamo.Name = "dtpPrestamo";
            dtpPrestamo.Size = new Size(250, 27);
            dtpPrestamo.TabIndex = 16;
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.Location = new Point(538, 267);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new Size(250, 27);
            dtpDevolucion.TabIndex = 17;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblResultadoMora
            // 
            lblResultadoMora.AutoSize = true;
            lblResultadoMora.Location = new Point(366, 267);
            lblResultadoMora.Name = "lblResultadoMora";
            lblResultadoMora.Size = new Size(114, 20);
            lblResultadoMora.TabIndex = 18;
            lblResultadoMora.Text = "Resultado Mora";
            lblResultadoMora.Click += lblResultadoMora_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultadoMora);
            Controls.Add(dtpDevolucion);
            Controls.Add(dtpPrestamo);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(txtDevuelto);
            Controls.Add(txtDias);
            Controls.Add(txtFecha);
            Controls.Add(txtCodigo);
            Controls.Add(txtTitulo);
            Controls.Add(txtEstudiante);
            Controls.Add(lblDevuelto);
            Controls.Add(lblFechaLimite);
            Controls.Add(lblDias);
            Controls.Add(lblFecha);
            Controls.Add(lblCodigo);
            Controls.Add(lblTitulo);
            Controls.Add(lblEstudiante);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstudiante;
        private Label lblTitulo;
        private Label lblCodigo;
        private Label lblFecha;
        private Label lblDias;
        private Label lblFechaLimite;
        private Label lblDevuelto;
        private TextBox txtEstudiante;
        private TextBox txtTitulo;
        private TextBox txtCodigo;
        private TextBox txtFecha;
        private TextBox txtDias;
        private TextBox txtDevuelto;
        private Button btnPrestar;
        private Button btnDevolver;
        private Button btnSalir;
        private DateTimePicker dtpPrestamo;
        private DateTimePicker dtpDevolucion;
        private ErrorProvider errorProvider1;
        private Label lblResultadoMora;
    }
}
