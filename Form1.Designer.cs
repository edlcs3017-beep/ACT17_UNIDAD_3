namespace act17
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
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            grpEntradas = new GroupBox();
            btnReiniciar = new Button();
            btnActualizar = new Button();
            numTemperatura = new NumericUpDown();
            numNivel = new NumericUpDown();
            lblTempEntrada = new Label();
            lblNivelEntrada = new Label();
            grpLecturas = new GroupBox();
            prgNivel = new ProgressBar();
            lblEstado = new Label();
            lblTemperaturaActual = new Label();
            lblNivelActual = new Label();
            grpEntradas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTemperatura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNivel).BeginInit();
            grpLecturas.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(22, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(397, 50);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Monitoreo de Tanque";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.White;
            lblSubtitulo.ForeColor = Color.FromArgb(71, 85, 105);
            lblSubtitulo.Location = new Point(26, 85);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(275, 23);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Lecturas simuladas para la práctica";
            // 
            // grpEntradas
            // 
            grpEntradas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpEntradas.BackColor = Color.White;
            grpEntradas.Controls.Add(btnReiniciar);
            grpEntradas.Controls.Add(btnActualizar);
            grpEntradas.Controls.Add(numTemperatura);
            grpEntradas.Controls.Add(numNivel);
            grpEntradas.Controls.Add(lblTempEntrada);
            grpEntradas.Controls.Add(lblNivelEntrada);
            grpEntradas.Location = new Point(26, 116);
            grpEntradas.Name = "grpEntradas";
            grpEntradas.Size = new Size(334, 307);
            grpEntradas.TabIndex = 2;
            grpEntradas.TabStop = false;
            grpEntradas.Text = "Capturas de medición";
            // 
            // btnReiniciar
            // 
            btnReiniciar.BackColor = Color.FromArgb(233, 238, 245);
            btnReiniciar.FlatAppearance.BorderSize = 0;
            btnReiniciar.FlatStyle = FlatStyle.Flat;
            btnReiniciar.ForeColor = Color.Black;
            btnReiniciar.Location = new Point(187, 217);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(125, 45);
            btnReiniciar.TabIndex = 3;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = false;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.AutoEllipsis = true;
            btnActualizar.BackColor = Color.FromArgb(29, 78, 216);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(18, 217);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(158, 45);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // numTemperatura
            // 
            numTemperatura.Location = new Point(18, 157);
            numTemperatura.Name = "numTemperatura";
            numTemperatura.Size = new Size(198, 30);
            numTemperatura.TabIndex = 1;
            numTemperatura.Value = new decimal(new int[] { 28, 0, 0, 0 });
            // 
            // numNivel
            // 
            numNivel.Location = new Point(18, 69);
            numNivel.Name = "numNivel";
            numNivel.Size = new Size(198, 30);
            numNivel.TabIndex = 0;
            numNivel.Value = new decimal(new int[] { 65, 0, 0, 0 });
            // 
            // lblTempEntrada
            // 
            lblTempEntrada.AutoSize = true;
            lblTempEntrada.Location = new Point(18, 122);
            lblTempEntrada.Name = "lblTempEntrada";
            lblTempEntrada.Size = new Size(128, 23);
            lblTempEntrada.TabIndex = 1;
            lblTempEntrada.Text = "Temperatura °C";
            // 
            // lblNivelEntrada
            // 
            lblNivelEntrada.AutoSize = true;
            lblNivelEntrada.Location = new Point(18, 41);
            lblNivelEntrada.Name = "lblNivelEntrada";
            lblNivelEntrada.Size = new Size(154, 23);
            lblNivelEntrada.TabIndex = 0;
            lblNivelEntrada.Text = "Nivel del tanque %";
            // 
            // grpLecturas
            // 
            grpLecturas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpLecturas.BackColor = Color.White;
            grpLecturas.Controls.Add(prgNivel);
            grpLecturas.Controls.Add(lblEstado);
            grpLecturas.Controls.Add(lblTemperaturaActual);
            grpLecturas.Controls.Add(lblNivelActual);
            grpLecturas.Location = new Point(387, 116);
            grpLecturas.Name = "grpLecturas";
            grpLecturas.Size = new Size(502, 307);
            grpLecturas.TabIndex = 3;
            grpLecturas.TabStop = false;
            grpLecturas.Text = "Última Lectura";
            // 
            // prgNivel
            // 
            prgNivel.Location = new Point(18, 78);
            prgNivel.Name = "prgNivel";
            prgNivel.Size = new Size(466, 22);
            prgNivel.Style = ProgressBarStyle.Continuous;
            prgNivel.TabIndex = 3;
            // 
            // lblEstado
            // 
            lblEstado.BackColor = Color.FromArgb(233, 238, 245);
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(18, 195);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(128, 28);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Sin Lectura";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTemperaturaActual
            // 
            lblTemperaturaActual.AutoSize = true;
            lblTemperaturaActual.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTemperaturaActual.Location = new Point(18, 130);
            lblTemperaturaActual.Name = "lblTemperaturaActual";
            lblTemperaturaActual.Size = new Size(244, 28);
            lblTemperaturaActual.TabIndex = 1;
            lblTemperaturaActual.Text = "Temperatura: Sin lectura";
            // 
            // lblNivelActual
            // 
            lblNivelActual.AutoSize = true;
            lblNivelActual.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNivelActual.Location = new Point(18, 39);
            lblNivelActual.Name = "lblNivelActual";
            lblNivelActual.Size = new Size(174, 28);
            lblNivelActual.TabIndex = 0;
            lblNivelActual.Text = "Nivel: Sin lectura";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(246, 248, 251);
            ClientSize = new Size(1515, 738);
            Controls.Add(grpLecturas);
            Controls.Add(grpEntradas);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(24, 39, 56);
            MinimumSize = new Size(850, 450);
            Name = "Form1";
            Text = "Form1";
            grpEntradas.ResumeLayout(false);
            grpEntradas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTemperatura).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNivel).EndInit();
            grpLecturas.ResumeLayout(false);
            grpLecturas.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private GroupBox grpEntradas;
        private GroupBox grpLecturas;
        private Label lblTempEntrada;
        private Label lblNivelEntrada;
        private NumericUpDown numTemperatura;
        private NumericUpDown numNivel;
        private Button btnActualizar;
        private Button btnReiniciar;
        private Label lblNivelActual;
        private Label lblTemperaturaActual;
        private Label lblEstado;
        private ProgressBar prgNivel;
    }
}
