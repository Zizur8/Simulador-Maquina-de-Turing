using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimuladorMaquinaTuring
{
    public partial class Form1 : Form
    {
        private MaquinaTuring miMaquina;

        private ToolTip toolTip1 = new ToolTip();

        public Form1()
        {
            InitializeComponent();
            miMaquina = new MaquinaTuring();

            LlenarOpcionesDeAccion();
            GenerarTooltips();
        }

        private void GenerarTooltips() {
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 200;
            toolTip1.ReshowDelay = 200;
            toolTip1.ShowAlways = true;

            toolTip1.SetToolTip(txtCadena, "Escribe aquí la cadena inicial de la cinta."); 
            toolTip1.SetToolTip(txtAlfabeto, "Define el alfabeto de símbolos permitidos, separados por comas.");
            toolTip1.SetToolTip(numPosicionInicial, "Selecciona la posición inicial del cabezal."); 
            toolTip1.SetToolTip(btnIniciar, "Inicia la máquina con la configuración actual.");
            toolTip1.SetToolTip(lstPrograma, "Lista de instrucciones agregadas a la máquina.");
        }

        private void LlenarOpcionesDeAccion()
        {
            cmbAccion.Items.AddRange(new string[] {
                "Mover Derecha", "Mover Izquierda", "Mantener",
                "Escribir", "Buscar Derecha", "Buscar Izquierda",
                "Buscar Derecha Diferente", "Buscar Izquierda Diferente",
                "Guardar en Variable", "Escribir de Variable", "Salto Condicional"
            });
            cmbAccion.SelectedIndex = 0;
        }
        private void ActualizarPantalla()
        {
            flpCinta.Controls.Clear();

            string contenidoCinta = miMaquina.MiCinta.ObtenerContenido();

            for (int i = 0; i < contenidoCinta.Length; i++)
            {
                Label celda = new Label();
                celda.Text = contenidoCinta[i].ToString();
                celda.Width = 40;
                celda.Height = 40;
                celda.TextAlign = ContentAlignment.MiddleCenter;
                celda.Font = new Font("Arial", 14, FontStyle.Bold);
                celda.BorderStyle = BorderStyle.FixedSingle;

                if (i == miMaquina.MiCabezal.Posicion)
                {
                    celda.BackColor = Color.Yellow;
                }
                else
                {
                    celda.BackColor = Color.White;
                }

                flpCinta.Controls.Add(celda);
            }

            txtLogs.Text = string.Join(Environment.NewLine, miMaquina.HistorialLog);

            txtLogs.SelectionStart = txtLogs.Text.Length;
            txtLogs.ScrollToCaret();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                string alfabeto = txtAlfabeto.Text;
                string cadena = txtCadena.Text;
                int posInicial = (int)numPosicionInicial.Value;

                if (string.IsNullOrWhiteSpace(alfabeto)) throw new Exception("El alfabeto no puede estar vacío.");
                if (string.IsNullOrEmpty(cadena)) cadena = MaquinaTuring.Blanco.ToString();

                miMaquina.Configurar(cadena, posInicial, alfabeto);

                btnSiguientePaso.Enabled = true;
                btnEjecutarTodo.Enabled = true;

                ActualizarPantalla();

                MessageBox.Show("¡Máquina inicializada y lista para programar!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAgregarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAccion.SelectedItem == null) throw new Exception("Selecciona una acción primero.");
                string accion = cmbAccion.SelectedItem.ToString();

                string parametro = txtParametro.Text;

                if (accion != "Mover Derecha" && accion != "Mover Izquierda" && accion != "Mantener")
                {
                    if (string.IsNullOrWhiteSpace(parametro))
                    {
                        MessageBox.Show("Esta acción requiere que ingreses un parámetro.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                bool esFinal = chkEstadoFinal.Checked;
                miMaquina.AgregarEstado(accion, parametro, esFinal);
                chkEstadoFinal.Checked = false;

                var ultimoEstado = miMaquina.Programa[miMaquina.Programa.Count - 1];

                lstPrograma.Items.Add(ultimoEstado.ToString());


                if (lblNotacionFormal.Text == " " || string.IsNullOrWhiteSpace(lblNotacionFormal.Text))
                {
                    lblNotacionFormal.Text = "➔ " + ultimoEstado.ObtenerNotacionFormal();
                }
                else
                {
                    lblNotacionFormal.Text += " ➔ " + ultimoEstado.ObtenerNotacionFormal();
                }

                txtParametro.Clear();
                txtParametro.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProcesarUnPaso()
        {
            miMaquina.EjecutarSiguienteEstado();

            ActualizarPantalla();

            if (miMaquina.EstadoActual < lstPrograma.Items.Count && !miMaquina.Fallo)
            {
                lstPrograma.SelectedIndex = miMaquina.EstadoActual;
            }

            if (miMaquina.HaTerminadoExitosamente())
            {
                MessageBox.Show("Cadena Aceptada. La máquina se detuvo en un Estado Final.",
                                "Aceptado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSiguientePaso.Enabled = false;
                btnEjecutarTodo.Enabled = false;
            }
            else if (miMaquina.HaTerminadoRechazado())
            {
                MessageBox.Show("Cadena Rechazada. El programa terminó de leer las instrucciones, pero no alcanzó un Estado Final.",
                                "Rechazado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnSiguientePaso.Enabled = false;
                btnEjecutarTodo.Enabled = false;
            }
            else if (miMaquina.Fallo)
            {
                MessageBox.Show("Ejecución detenida. Error encontrado.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSiguientePaso.Enabled = false;
                btnEjecutarTodo.Enabled = false;
            }
        }

        private void btnSiguientePaso_Click(object sender, EventArgs e)
        {
            ProcesarUnPaso();
        }
        private async void btnEjecutarTodo_Click(object sender, EventArgs e)
        {
            btnSiguientePaso.Enabled = false;
            btnEjecutarTodo.Enabled = false;

            while (miMaquina.EstadoActual < miMaquina.Programa.Count && !miMaquina.Aceptado && !miMaquina.Fallo)
            {
                ProcesarUnPaso();


                await Task.Delay(500);
            }
        }

        private void btnLimpiarMT_Click(object sender, EventArgs e)
        {
            lstPrograma.Items.Clear();
            lblNotacionFormal.Text = " ";
            miMaquina.Programa.Clear();

            MessageBox.Show("Máquina Turing limpiada.", "Limpiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnInsertarBlanco_Click(object sender, EventArgs e)
        {
            txtParametro.Text = MaquinaTuring.Blanco.ToString();
            txtParametro.Focus();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void lstPrograma_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
