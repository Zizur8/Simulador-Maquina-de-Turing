namespace SimuladorMaquinaTuring
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAlfabeto = new System.Windows.Forms.TextBox();
            this.numPosicionInicial = new System.Windows.Forms.NumericUpDown();
            this.txtCadena = new System.Windows.Forms.TextBox();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.flpCinta = new System.Windows.Forms.FlowLayoutPanel();
            this.txtLogs = new System.Windows.Forms.TextBox();
            this.btnSiguientePaso = new System.Windows.Forms.Button();
            this.cmbAccion = new System.Windows.Forms.ComboBox();
            this.txtParametro = new System.Windows.Forms.TextBox();
            this.btnAgregarEstado = new System.Windows.Forms.Button();
            this.lstPrograma = new System.Windows.Forms.ListBox();
            this.lblNotacionFormal = new System.Windows.Forms.Label();
            this.btnEjecutarTodo = new System.Windows.Forms.Button();
            this.chkEstadoFinal = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnLimpiarMT = new System.Windows.Forms.Button();
            this.btnInsertarBlanco = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numPosicionInicial)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(70, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Alfabeto";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(70, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cadena Inicial";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(70, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Posición Inicial";
            // 
            // txtAlfabeto
            // 
            this.txtAlfabeto.Location = new System.Drawing.Point(189, 21);
            this.txtAlfabeto.Name = "txtAlfabeto";
            this.txtAlfabeto.Size = new System.Drawing.Size(100, 20);
            this.txtAlfabeto.TabIndex = 3;
            this.txtAlfabeto.Text = "0,1";
            // 
            // numPosicionInicial
            // 
            this.numPosicionInicial.Location = new System.Drawing.Point(189, 86);
            this.numPosicionInicial.Name = "numPosicionInicial";
            this.numPosicionInicial.Size = new System.Drawing.Size(120, 20);
            this.numPosicionInicial.TabIndex = 4;
            // 
            // txtCadena
            // 
            this.txtCadena.Location = new System.Drawing.Point(189, 53);
            this.txtCadena.Name = "txtCadena";
            this.txtCadena.Size = new System.Drawing.Size(100, 20);
            this.txtCadena.TabIndex = 5;
            this.txtCadena.Text = "10101";
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(144, 136);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(75, 23);
            this.btnIniciar.TabIndex = 6;
            this.btnIniciar.Text = "Iniciar Máquina";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // flpCinta
            // 
            this.flpCinta.AutoScroll = true;
            this.flpCinta.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.flpCinta.Location = new System.Drawing.Point(430, 21);
            this.flpCinta.Name = "flpCinta";
            this.flpCinta.Size = new System.Drawing.Size(676, 45);
            this.flpCinta.TabIndex = 7;
            // 
            // txtLogs
            // 
            this.txtLogs.Location = new System.Drawing.Point(430, 85);
            this.txtLogs.Multiline = true;
            this.txtLogs.Name = "txtLogs";
            this.txtLogs.ReadOnly = true;
            this.txtLogs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLogs.Size = new System.Drawing.Size(334, 158);
            this.txtLogs.TabIndex = 8;
            // 
            // btnSiguientePaso
            // 
            this.btnSiguientePaso.Enabled = false;
            this.btnSiguientePaso.Location = new System.Drawing.Point(801, 86);
            this.btnSiguientePaso.Name = "btnSiguientePaso";
            this.btnSiguientePaso.Size = new System.Drawing.Size(108, 23);
            this.btnSiguientePaso.TabIndex = 9;
            this.btnSiguientePaso.Text = "Siguiente Paso";
            this.btnSiguientePaso.UseVisualStyleBackColor = true;
            this.btnSiguientePaso.Click += new System.EventHandler(this.btnSiguientePaso_Click);
            // 
            // cmbAccion
            // 
            this.cmbAccion.DropDownWidth = 150;
            this.cmbAccion.FormattingEnabled = true;
            this.cmbAccion.Location = new System.Drawing.Point(16, 338);
            this.cmbAccion.Name = "cmbAccion";
            this.cmbAccion.Size = new System.Drawing.Size(121, 21);
            this.cmbAccion.TabIndex = 10;
            // 
            // txtParametro
            // 
            this.txtParametro.Location = new System.Drawing.Point(16, 401);
            this.txtParametro.Name = "txtParametro";
            this.txtParametro.Size = new System.Drawing.Size(100, 20);
            this.txtParametro.TabIndex = 11;
            // 
            // btnAgregarEstado
            // 
            this.btnAgregarEstado.Location = new System.Drawing.Point(158, 398);
            this.btnAgregarEstado.Name = "btnAgregarEstado";
            this.btnAgregarEstado.Size = new System.Drawing.Size(113, 23);
            this.btnAgregarEstado.TabIndex = 12;
            this.btnAgregarEstado.Text = "Agregar Instrucción";
            this.btnAgregarEstado.UseVisualStyleBackColor = true;
            this.btnAgregarEstado.Click += new System.EventHandler(this.btnAgregarEstado_Click);
            // 
            // lstPrograma
            // 
            this.lstPrograma.FormattingEnabled = true;
            this.lstPrograma.Location = new System.Drawing.Point(416, 320);
            this.lstPrograma.Name = "lstPrograma";
            this.lstPrograma.Size = new System.Drawing.Size(245, 108);
            this.lstPrograma.TabIndex = 13;
            // 
            // lblNotacionFormal
            // 
            this.lblNotacionFormal.Font = new System.Drawing.Font("Book Antiqua", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotacionFormal.Location = new System.Drawing.Point(31, 457);
            this.lblNotacionFormal.Name = "lblNotacionFormal";
            this.lblNotacionFormal.Size = new System.Drawing.Size(1062, 62);
            this.lblNotacionFormal.TabIndex = 14;
            // 
            // btnEjecutarTodo
            // 
            this.btnEjecutarTodo.Enabled = false;
            this.btnEjecutarTodo.Location = new System.Drawing.Point(801, 136);
            this.btnEjecutarTodo.Name = "btnEjecutarTodo";
            this.btnEjecutarTodo.Size = new System.Drawing.Size(108, 34);
            this.btnEjecutarTodo.TabIndex = 15;
            this.btnEjecutarTodo.Text = "Ejecutar Máquina Completa";
            this.btnEjecutarTodo.UseVisualStyleBackColor = true;
            this.btnEjecutarTodo.Click += new System.EventHandler(this.btnEjecutarTodo_Click);
            // 
            // chkEstadoFinal
            // 
            this.chkEstadoFinal.AutoSize = true;
            this.chkEstadoFinal.Location = new System.Drawing.Point(169, 340);
            this.chkEstadoFinal.Name = "chkEstadoFinal";
            this.chkEstadoFinal.Size = new System.Drawing.Size(84, 17);
            this.chkEstadoFinal.TabIndex = 16;
            this.chkEstadoFinal.Text = "Estado Final";
            this.chkEstadoFinal.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 382);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Parámetro:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 319);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Acciones:";
            // 
            // btnLimpiarMT
            // 
            this.btnLimpiarMT.Location = new System.Drawing.Point(293, 338);
            this.btnLimpiarMT.Name = "btnLimpiarMT";
            this.btnLimpiarMT.Size = new System.Drawing.Size(100, 34);
            this.btnLimpiarMT.TabIndex = 19;
            this.btnLimpiarMT.Text = "Limpiar Máquina Compuesta";
            this.btnLimpiarMT.UseVisualStyleBackColor = true;
            this.btnLimpiarMT.Click += new System.EventHandler(this.btnLimpiarMT_Click);
            // 
            // btnInsertarBlanco
            // 
            this.btnInsertarBlanco.Location = new System.Drawing.Point(304, 391);
            this.btnInsertarBlanco.Name = "btnInsertarBlanco";
            this.btnInsertarBlanco.Size = new System.Drawing.Size(75, 23);
            this.btnInsertarBlanco.TabIndex = 20;
            this.btnInsertarBlanco.Text = "Escribir ∆";
            this.btnInsertarBlanco.UseVisualStyleBackColor = true;
            this.btnInsertarBlanco.Click += new System.EventHandler(this.btnInsertarBlanco_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1142, 540);
            this.Controls.Add(this.btnInsertarBlanco);
            this.Controls.Add(this.btnLimpiarMT);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chkEstadoFinal);
            this.Controls.Add(this.btnEjecutarTodo);
            this.Controls.Add(this.lblNotacionFormal);
            this.Controls.Add(this.lstPrograma);
            this.Controls.Add(this.btnAgregarEstado);
            this.Controls.Add(this.txtParametro);
            this.Controls.Add(this.cmbAccion);
            this.Controls.Add(this.btnSiguientePaso);
            this.Controls.Add(this.txtLogs);
            this.Controls.Add(this.flpCinta);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.txtCadena);
            this.Controls.Add(this.numPosicionInicial);
            this.Controls.Add(this.txtAlfabeto);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numPosicionInicial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAlfabeto;
        private System.Windows.Forms.NumericUpDown numPosicionInicial;
        private System.Windows.Forms.TextBox txtCadena;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.FlowLayoutPanel flpCinta;
        private System.Windows.Forms.TextBox txtLogs;
        private System.Windows.Forms.Button btnSiguientePaso;
        private System.Windows.Forms.ComboBox cmbAccion;
        private System.Windows.Forms.TextBox txtParametro;
        private System.Windows.Forms.Button btnAgregarEstado;
        private System.Windows.Forms.ListBox lstPrograma;
        private System.Windows.Forms.Label lblNotacionFormal;
        private System.Windows.Forms.Button btnEjecutarTodo;
        private System.Windows.Forms.CheckBox chkEstadoFinal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnLimpiarMT;
        private System.Windows.Forms.Button btnInsertarBlanco;
    }
}

