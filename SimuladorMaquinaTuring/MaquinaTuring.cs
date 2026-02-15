using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace SimuladorMaquinaTuring
{
    public class MaquinaTuring
    {
        //Atributos-Propiedades
        public Cinta MiCinta { get; private set; }
        public Cabezal MiCabezal { get; private set; }
        public Dictionary<string, char> Variables { get; private set; }
        public HashSet<char> Alfabeto { get; private set; }


        public List<Estado> Programa { get; private set; }
        public int EstadoActual { get; private set; } 
        public List<string> HistorialLog { get; private set; }

        public bool Fallo { get; private set; }
        public bool Aceptado { get; private set; } 

        private const int LIMITE_BUSQUEDA = 10;

        public const char Blanco = '∆';

        // Métodos
        public MaquinaTuring()
        {
            Variables = new Dictionary<string, char>();
            Programa = new List<Estado>();
            HistorialLog = new List<string>();
            EstadoActual = 0;
        }

        public void Configurar(string cadenaEntrada, int posCabezal, string alfabetoStr)
        {
            MiCinta = new Cinta(cadenaEntrada);
            MiCabezal = new Cabezal(MiCinta, posCabezal);
            Variables.Clear();
            HistorialLog.Clear();
            EstadoActual = 0;

            Alfabeto = new HashSet<char>(alfabetoStr.Replace(" ", "").Split(',').Select(s => s[0]));

            Fallo = false;
            Aceptado = false;
        }

        public void AgregarEstado(string accion, string parametro, bool esFinal)
        {
            Programa.Add(new Estado { Accion = accion, Parametro = parametro, EsFinal = esFinal });
        }

        public void EjecutarSiguienteEstado()
        {
            if (Fallo || EstadoActual >= Programa.Count)
            {
                return;
            }

            Estado paso = Programa[EstadoActual];
            string log = $"Paso {EstadoActual + 1}: {paso.Accion} {paso.Parametro}";

            bool saltoRealizado = false;

            try
            {
                switch (paso.Accion)
                {
                    // --- Movimiento ---
                    case "Mover Derecha":
                        MiCabezal.MoverDerecha();
                        log += $" -> Nueva Pos: {MiCabezal.Posicion}";
                        break;

                    case "Mover Izquierda":
                        MiCabezal.MoverIzquierda(); 
                        log += $" -> Nueva Pos: {MiCabezal.Posicion}";
                        break;

                    case "Mantener":
                        log += $" -> Se mantuvo en la Pos: {MiCabezal.Posicion}";
                        break;

                    // --- Escritura ---
                    case "Escribir":
                        char simbolo = paso.Parametro[0];
                        MiCabezal.Escribir(simbolo);

                        if (simbolo == Blanco)
                            log += " -> Borró la celda (Escribió Blanco)";
                        else if (Alfabeto.Contains(simbolo))
                            log += $" -> Escribió '{simbolo}'";
                        else
                            log += $" -> Escribió Marca '{simbolo}' (Auxiliar)";
                        break;

                    // --- Búsqueda (igual a)---
                    case "Buscar Derecha":
                        char objDer = paso.Parametro[0];
                        log += $" -> Buscando '{objDer}' a la derecha...";
                        int contDer = 0;
                        while (MiCabezal.Leer() != objDer)
                        {
                            MiCabezal.MoverDerecha();
                            if (++contDer > LIMITE_BUSQUEDA) throw new Exception("Problema de la parada.");
                        }
                        break;

                    case "Buscar Izquierda":
                        char objIzq = paso.Parametro[0];
                        log += $" -> Buscando '{objIzq}' a la izquierda...";
                        int contIzq = 0;
                        while (MiCabezal.Leer() != objIzq)
                        {
                            MiCabezal.MoverIzquierda();
                            if (++contIzq > LIMITE_BUSQUEDA) throw new Exception("Problema de la parada.");
                        }
                        break;

                    // --- Búsqueda (diferente de) ---
                    case "Buscar Derecha Diferente":
                        char noObjDer = paso.Parametro[0];
                        log += $" -> Buscando diferente a '{noObjDer}' a la derecha...";
                        int contNoDer = 0;
                        while (MiCabezal.Leer() == noObjDer)
                        {
                            MiCabezal.MoverDerecha();
                            if (++contNoDer > LIMITE_BUSQUEDA) throw new Exception("Problema de la parada.");
                        }
                        break;

                    case "Buscar Izquierda Diferente":
                        char noObjIzq = paso.Parametro[0];
                        log += $" -> Buscando diferente a '{noObjIzq}' a la izquierda...";
                        int contNoIzq = 0;
                        while (MiCabezal.Leer() == noObjIzq)
                        {
                            MiCabezal.MoverIzquierda();
                            if (++contNoIzq > LIMITE_BUSQUEDA) throw new Exception("Problema de la parada.");
                        }
                        break;

                    // --- Variables ---
                    case "Guardar en Variable":
                        string nomVar = paso.Parametro;
                        char valorLeido = MiCabezal.Leer();
                        Variables[nomVar] = valorLeido;
                        log += $" -> Guardó '{valorLeido}' en la variable '{nomVar}'";
                        break;

                    case "Escribir de Variable":
                        string nomVarEsc = paso.Parametro;
                        if (Variables.ContainsKey(nomVarEsc))
                        {
                            char valorVar = Variables[nomVarEsc];
                            MiCabezal.Escribir(valorVar);
                            log += $" -> Escribió '{valorVar}' desde '{nomVarEsc}'";
                        }
                        else
                        {
                            throw new Exception($"La variable '{nomVarEsc}' no ha sido definida.");
                        }
                        break;

                    // --- Condiciones/Bifurcaciones ---
                    case "Salto Condicional":
                        // Formato esperado: "0,1:3" (Si lee 0 o 1, salta al paso 3)
                        string[] partes = paso.Parametro.Split(':');
                        string esperados = partes[0];
                        int pasoDestino = int.Parse(partes[1]) - 1; 

                        char simboloActual = MiCabezal.Leer();

                        if (esperados.Contains(simboloActual))
                        {
                            EstadoActual = pasoDestino;
                            log += $" -> Leyó '{simboloActual}', saltó al paso {pasoDestino + 1}";
                            saltoRealizado = true;
                        }
                        else
                        {
                        }
                        break;  
                }

                HistorialLog.Add(log);

                if (!saltoRealizado)
                {
                    EstadoActual++;
                }

                if (paso.EsFinal)
                {
                    Aceptado = true;
                    EstadoActual = Programa.Count;
                    HistorialLog.Add("Máquina detenida en estado final. Cadena Aceptada.");
                }
            }
            catch (Exception ex)
            {
                // Si hubo Terminación Anormal o Ciclo Infinito:
                Fallo = true;
                HistorialLog.Add($"Error en el paso {EstadoActual + 1}");
                HistorialLog.Add($"Causa: {ex.Message}");
            }
        }
        public bool HaTerminadoExitosamente()
        {
            return Aceptado;
        }

        public bool HaTerminadoRechazado()
        {
            return !Fallo && !Aceptado && EstadoActual >= Programa.Count;
        }
    }

    public class Estado
    {
        public string Accion { get; set; }
        public string Parametro { get; set; }

        public bool EsFinal { get; set; }

        public override string ToString()
        {
            string textoBase = $"{Accion} {(string.IsNullOrEmpty(Parametro) ? "" : "[" + Parametro + "]")}";
            return textoBase + (EsFinal ? " (Paso Final)" : "");
        }

        public string ObtenerNotacionFormal()
        {
            switch (Accion)
            {
                case "Mover Derecha": return "D";
                case "Mover Izquierda": return "I";
                case "Mantener": return "N";
                case "Escribir": return Parametro;
                case "Escribir de Variable": return Parametro;

                case "Buscar Derecha": return $"D({Parametro})";
                case "Buscar Izquierda": return $"I({Parametro})";

                case "Buscar Derecha Diferente": return $"D(¬{Parametro})";
                case "Buscar Izquierda Diferente": return $"I(¬{Parametro})";

                case "Guardar en Variable": return $"}}--{Parametro}>";

                case "Salto Condicional":
                    string[] p = Parametro.Split(':');
                    return $"[{p[0]} ➔ Paso {p[1]}]";


                default: return "?";
            }
        }
    }
}
