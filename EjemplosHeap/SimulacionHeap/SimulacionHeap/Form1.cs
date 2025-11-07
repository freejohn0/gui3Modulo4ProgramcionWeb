using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimulacionHeap
{
    public partial class Form1 : Form
    {
        private Heap heap = new Heap();
        private readonly Font nodeFont = new Font("Segoe UI", 9, FontStyle.Bold);
        private readonly int nodeRadius = 22;
        private readonly int verticalSpacing = 70;
        private readonly int marginTop = 20;
        private readonly int marginSides = 20;
        public Form1()
        {
            InitializeComponent();
            tabHeap.Paint += TabHeap_Paint;
            btnAgregar.Click += btnAgregar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnOrdenar.Click += btnOrdenar_Click;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            if (int.TryParse(txtValor.Text, out int valor))
            {
                heap.Insertar(valor);
                txtValor.Clear();
                txtValor.Focus();
                tabHeap.Invalidate();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
                return;
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            heap.Limpiar();
            tabHeap.Invalidate();
        }
        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (heap.Count == 0)
            {
                MessageBox.Show("El heap está vacío.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<int> ordenado = heap.ObtenerOrdenadoDesc();
            MessageBox.Show("Orden descendente: " + string.Join(", ", ordenado),
                            "HeapSort (simulado)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void TabHeap_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(tabHeap.BackColor);

            var elementos = heap.Elementos;
            if (elementos.Count == 0)
            {
                string msg = "Heap vacío. Agregue valores.";
                SizeF sz = g.MeasureString(msg, nodeFont);
                g.DrawString(msg, nodeFont, Brushes.DarkMagenta,
                    (tabHeap.Width - sz.Width) / 2, (tabHeap.Height - sz.Height) / 2);
                return;
            }

            int width = tabHeap.ClientSize.Width - marginSides * 2;
            var posiciones = new PointF[elementos.Count];

            for (int i = 0; i < elementos.Count; i++)
            {
                int nivel = (int)Math.Floor(Math.Log(i + 1, 2));
                int primer = (1 << nivel) - 1;
                int pos = i - primer;
                int total = 1 << nivel;

                float esp = (float)width / total;
                float x = marginSides + esp * (pos + 0.5f);
                float y = marginTop + nivel * verticalSpacing + nodeRadius;

                posiciones[i] = new PointF(x, y);
            }

            using (Pen pen = new Pen(Color.MediumVioletRed, 2))
            {
                for (int i = 0; i < elementos.Count; i++)
                {
                    int izq = 2 * i + 1, der = 2 * i + 2;
                    if (izq < elementos.Count) g.DrawLine(pen, posiciones[i], posiciones[izq]);
                    if (der < elementos.Count) g.DrawLine(pen, posiciones[i], posiciones[der]);
                }
            }

            for (int i = 0; i < elementos.Count; i++)
            {
                float cx = posiciones[i].X;
                float cy = posiciones[i].Y;
                RectangleF r = new RectangleF(cx - nodeRadius, cy - nodeRadius, nodeRadius * 2, nodeRadius * 2);

                using (Brush back = new SolidBrush(Color.FromArgb(255, 230, 200)))
                using (Pen border = new Pen(Color.DarkMagenta, 2))
                {
                    g.FillEllipse(back, r);
                    g.DrawEllipse(border, r);
                }
                string text = elementos[i].ToString();
                SizeF size = g.MeasureString(text, nodeFont);
                g.DrawString(text, nodeFont, Brushes.DarkMagenta, cx - size.Width / 2, cy - size.Height / 2);
            }
        }
    }
}