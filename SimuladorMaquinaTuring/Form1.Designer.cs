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
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.numPosicionInicial)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Alfabeto";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cadena Inicial";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Posición Inicial";
            // 
            // txtAlfabeto
            // 
            this.txtAlfabeto.Location = new System.Drawing.Point(143, 28);
            this.txtAlfabeto.Name = "txtAlfabeto";
            this.txtAlfabeto.Size = new System.Drawing.Size(100, 20);
            this.txtAlfabeto.TabIndex = 3;
            this.txtAlfabeto.Text = "0,1";
            // 
            // numPosicionInicial
            // 
            this.numPosicionInicial.Location = new System.Drawing.Point(143, 93);
            this.numPosicionInicial.Name = "numPosicionInicial";
            this.numPosicionInicial.Size = new System.Drawing.Size(120, 20);
            this.numPosicionInicial.TabIndex = 4;
            // 
            // txtCadena
            // 
            this.txtCadena.Location = new System.Drawing.Point(143, 60);
            this.txtCadena.Name = "txtCadena";
            this.txtCadena.Size = new System.Drawing.Size(100, 20);
            this.txtCadena.TabIndex = 5;
            this.txtCadena.Text = "10101";
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(50, 183);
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
            this.flpCinta.BackColor = System.Drawing.Color.AntiqueWhite;
            this.flpCinta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpCinta.Location = new System.Drawing.Point(394, 24);
            this.flpCinta.Name = "flpCinta";
            this.flpCinta.Size = new System.Drawing.Size(676, 45);
            this.flpCinta.TabIndex = 7;
            // 
            // txtLogs
            // 
            this.txtLogs.Location = new System.Drawing.Point(19, 21);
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
            this.btnSiguientePaso.Location = new System.Drawing.Point(131, 183);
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
            this.cmbAccion.Location = new System.Drawing.Point(94, 16);
            this.cmbAccion.Name = "cmbAccion";
            this.cmbAccion.Size = new System.Drawing.Size(121, 21);
            this.cmbAccion.TabIndex = 10;
            // 
            // txtParametro
            // 
            this.txtParametro.Location = new System.Drawing.Point(94, 42);
            this.txtParametro.Name = "txtParametro";
            this.txtParametro.Size = new System.Drawing.Size(121, 20);
            this.txtParametro.TabIndex = 11;
            // 
            // btnAgregarEstado
            // 
            this.btnAgregarEstado.Location = new System.Drawing.Point(226, 45);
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
            this.lstPrograma.Location = new System.Drawing.Point(27, 149);
            this.lstPrograma.Name = "lstPrograma";
            this.lstPrograma.Size = new System.Drawing.Size(245, 108);
            this.lstPrograma.TabIndex = 13;
            this.lstPrograma.SelectedIndexChanged += new System.EventHandler(this.lstPrograma_SelectedIndexChanged);
            // 
            // lblNotacionFormal
            // 
            this.lblNotacionFormal.Font = new System.Drawing.Font("Book Antiqua", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotacionFormal.Location = new System.Drawing.Point(16, 484);
            this.lblNotacionFormal.Name = "lblNotacionFormal";
            this.lblNotacionFormal.Size = new System.Drawing.Size(1062, 62);
            this.lblNotacionFormal.TabIndex = 14;
            // 
            // btnEjecutarTodo
            // 
            this.btnEjecutarTodo.Enabled = false;
            this.btnEjecutarTodo.Location = new System.Drawing.Point(245, 183);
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
            this.chkEstadoFinal.Location = new System.Drawing.Point(226, 19);
            this.chkEstadoFinal.Name = "chkEstadoFinal";
            this.chkEstadoFinal.Size = new System.Drawing.Size(84, 17);
            this.chkEstadoFinal.TabIndex = 16;
            this.chkEstadoFinal.Text = "Estado Final";
            this.chkEstadoFinal.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Parámetro:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Acciones:";
            // 
            // btnLimpiarMT
            // 
            this.btnLimpiarMT.Location = new System.Drawing.Point(27, 109);
            this.btnLimpiarMT.Name = "btnLimpiarMT";
            this.btnLimpiarMT.Size = new System.Drawing.Size(100, 34);
            this.btnLimpiarMT.TabIndex = 19;
            this.btnLimpiarMT.Text = "Limpiar Máquina Compuesta";
            this.btnLimpiarMT.UseVisualStyleBackColor = true;
            this.btnLimpiarMT.Click += new System.EventHandler(this.btnLimpiarMT_Click);
            // 
            // btnInsertarBlanco
            // 
            this.btnInsertarBlanco.Location = new System.Drawing.Point(226, 74);
            this.btnInsertarBlanco.Name = "btnInsertarBlanco";
            this.btnInsertarBlanco.Size = new System.Drawing.Size(75, 23);
            this.btnInsertarBlanco.TabIndex = 20;
            this.btnInsertarBlanco.Text = "Escribir ∆";
            this.btnInsertarBlanco.UseVisualStyleBackColor = true;
            this.btnInsertarBlanco.Click += new System.EventHandler(this.btnInsertarBlanco_Click);
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9F);
            this.label6.Location = new System.Drawing.Point(780, 134);
            this.label6.Name = "label6";
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label6.Size = new System.Drawing.Size(310, 60);
            this.label6.TabIndex = 21;
            this.label6.Text = "Este programa permite simular el funcionamiento\r\nde una máquina de Turing, propor" +
    "cionando un entorno\r\ngráfico sencillo para definir el alfabeto, la cadena inicia" +
    "l\r\ny las instrucciones de la máquina.";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(779, 99);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(183, 22);
            this.label7.TabIndex = 22;
            this.label7.Text = "Sobre el programa";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(780, 208);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(230, 16);
            this.label8.TabIndex = 23;
            this.label8.Text = "1.- Definir configuraciones iniciales\r\n";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(780, 298);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(0, 15);
            this.label11.TabIndex = 26;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(780, 233);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(164, 16);
            this.label12.TabIndex = 27;
            this.label12.Text = "2.- Agregar Instrucciones";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(780, 258);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(137, 16);
            this.label13.TabIndex = 28;
            this.label13.Text = "3.- Ejecutar Maquina";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(780, 283);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(264, 15);
            this.label14.TabIndex = 29;
            this.label14.Text = "* Presionar Iniciar para cargar la configuración.";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtAlfabeto);
            this.groupBox1.Controls.Add(this.numPosicionInicial);
            this.groupBox1.Controls.Add(this.txtCadena);
            this.groupBox1.Location = new System.Drawing.Point(21, 24);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(292, 139);
            this.groupBox1.TabIndex = 30;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configuración";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstPrograma);
            this.groupBox2.Controls.Add(this.cmbAccion);
            this.groupBox2.Controls.Add(this.txtParametro);
            this.groupBox2.Controls.Add(this.btnAgregarEstado);
            this.groupBox2.Controls.Add(this.chkEstadoFinal);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.btnLimpiarMT);
            this.groupBox2.Controls.Add(this.btnInsertarBlanco);
            this.groupBox2.Location = new System.Drawing.Point(21, 187);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(358, 294);
            this.groupBox2.TabIndex = 31;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Instrucciones";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtLogs);
            this.groupBox3.Controls.Add(this.btnSiguientePaso);
            this.groupBox3.Controls.Add(this.btnIniciar);
            this.groupBox3.Controls.Add(this.btnEjecutarTodo);
            this.groupBox3.Location = new System.Drawing.Point(400, 98);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(374, 232);
            this.groupBox3.TabIndex = 32;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Ejecutar";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1111, 585);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblNotacionFormal);
            this.Controls.Add(this.flpCinta);
            this.Name = "Form1";
            this.Text = "Simulador Maquina Turing";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numPosicionInicial)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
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
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}

