using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArbolBinario
{
    public partial class Form1 : Form
    {
        private Arbol arbol = new Arbol();

        public Form1()
        {
            InitializeComponent();
            // Crear botones adicionales en tiempo de ejecución (Eliminar y Buscar)
            CrearBotonesAdicionales();
        }

        private void CrearBotonesAdicionales()
        {
            // Botón Eliminar
            Button btnEliminar = new Button
            {
                Text = "Eliminar Nodo",
                BackColor = Color.Orchid,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(450, 60),
                Size = new Size(140, 35),
                Name = "btnEliminar"
            };
            btnEliminar.Click += BtnEliminar_Click;
            this.Controls.Add(btnEliminar);

            // Botón Buscar
            Button btnBuscar = new Button
            {
                Text = "Buscar Nodo",
                BackColor = Color.MediumVioletRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(600, 60),
                Size = new Size(140, 35),
                Name = "btnBuscar"
            };
            btnBuscar.Click += BtnBuscar_Click;
            this.Controls.Add(btnBuscar);
        }

        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int valor))
            {
                arbol.Insertar(valor);
                txtValor.Clear();
                txtValor.Focus();
                panelDibujo.Invalidate(); // Redibujar
            }
            else
            {
                MessageBox.Show("Ingrese un número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int valor))
            {
                arbol.Eliminar(valor);
                txtValor.Clear();
                txtValor.Focus();
                panelDibujo.Invalidate();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int valor))
            {
                bool encontrado = arbol.Buscar(valor);
                MessageBox.Show(encontrado ? $"Nodo {valor} encontrado ✅" : $"Nodo {valor} no existe ❌",
                                "Resultado de Búsqueda",
                                MessageBoxButtons.OK,
                                encontrado ? MessageBoxIcon.Information : MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show("Ingrese un número válido para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEnOrden_Click(object sender, EventArgs e)
        {
            txtRecorrido.Text = arbol.RecorridoEnOrden();
        }

        private void PanelDibujo_Paint(object sender, PaintEventArgs e)
        {
            arbol.Dibujar(e.Graphics, panelDibujo.Width / 2, 30, panelDibujo.Width / 4);
        }
    }

    // ========================================================
    // CLASES DE SOPORTE
    // ========================================================
    public class Nodo
    {
        public int Valor;
        public Nodo Izquierdo, Derecho;
        public Nodo(int valor) { Valor = valor; }
    }

    public class Arbol
    {
        private Nodo raiz;

        public void Insertar(int valor)
        {
            raiz = InsertarRec(raiz, valor);
        }

        private Nodo InsertarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return new Nodo(valor);
            if (valor < nodo.Valor) nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor) nodo.Derecho = InsertarRec(nodo.Derecho, valor);
            return nodo;
        }

        public bool Buscar(int valor)
        {
            return BuscarRec(raiz, valor);
        }

        private bool BuscarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return false;
            if (valor == nodo.Valor) return true;
            if (valor < nodo.Valor) return BuscarRec(nodo.Izquierdo, valor);
            return BuscarRec(nodo.Derecho, valor);
        }

        public void Eliminar(int valor)
        {
            raiz = EliminarRec(raiz, valor);
        }

        private Nodo EliminarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return null;

            if (valor < nodo.Valor)
                nodo.Izquierdo = EliminarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = EliminarRec(nodo.Derecho, valor);
            else
            {
                if (nodo.Izquierdo == null) return nodo.Derecho;
                else if (nodo.Derecho == null) return nodo.Izquierdo;

                nodo.Valor = MinValor(nodo.Derecho);
                nodo.Derecho = EliminarRec(nodo.Derecho, nodo.Valor);
            }
            return nodo;
        }

        private int MinValor(Nodo nodo)
        {
            int min = nodo.Valor;
            while (nodo.Izquierdo != null)
            {
                min = nodo.Izquierdo.Valor;
                nodo = nodo.Izquierdo;
            }
            return min;
        }

        public string RecorridoEnOrden()
        {
            return EnOrden(raiz).Trim();
        }

        private string EnOrden(Nodo nodo)
        {
            if (nodo == null) return "";
            return $"{EnOrden(nodo.Izquierdo)} {nodo.Valor} {EnOrden(nodo.Derecho)}";
        }

        public void Dibujar(Graphics g, int x, int y, int offset)
        {
            if (raiz != null)
                DibujarNodo(g, raiz, x, y, offset);
        }

        private void DibujarNodo(Graphics g, Nodo nodo, int x, int y, int offset)
        {
            if (nodo.Izquierdo != null)
            {
                g.DrawLine(Pens.MediumVioletRed, x, y, x - offset, y + 50);
                DibujarNodo(g, nodo.Izquierdo, x - offset, y + 50, offset / 2);
            }

            if (nodo.Derecho != null)
            {
                g.DrawLine(Pens.DeepPink, x, y, x + offset, y + 50);
                DibujarNodo(g, nodo.Derecho, x + offset, y + 50, offset / 2);
            }

            // Nodo visual
            g.FillEllipse(Brushes.MediumOrchid, x - 15, y - 15, 30, 30);
            g.DrawEllipse(Pens.DarkMagenta, x - 15, y - 15, 30, 30);
            g.DrawString(nodo.Valor.ToString(), new Font("Segoe UI", 9, FontStyle.Bold),
                         Brushes.White, x - 10, y - 8);
        }
    }
}
