using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Arbol_AVL
{
    public partial class Form1 : Form
    {
        private AVLTree avl;

        public Form1()
        {
            InitializeComponent();
            avl = new AVLTree();

            // Configurar panel para scroll
            panelDibujo.AutoScroll = true;
            panelDibujo.Paint += panelDibujo_Paint;

            // Eventos para RadioButtons
            rbPreOrden.CheckedChanged += rbtnPreOrden_CheckedChanged;
            rbEnOrden.CheckedChanged += rbtnEnOrden_CheckedChanged;
            rbPostOrden.CheckedChanged += rbtnPostOrden_CheckedChanged;
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int valor))
            {
                avl.Insert(valor);
                txtValor.Clear();
                txtResultado.Text = avl.InOrder();
                ActualizarAltura();
                panelDibujo.Invalidate();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }

        private void ActualizarAltura()
        {
            lblAltura.Text = $"Altura del Árbol: {avl.GetDepth()}";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int valor))
            {
                bool encontrado = avl.Search(valor);
                MessageBox.Show(encontrado ? "Valor encontrado." : "Valor no encontrado.");
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int valor))
            {
                avl.Delete(valor);
                txtResultado.Text = avl.InOrder();
                panelDibujo.Invalidate();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }

        private void panelDibujo_Paint(object sender, PaintEventArgs e)
        {
            if (avl.Root != null)
            {
                int depth = avl.GetDepth();
                int width = (int)Math.Pow(2, depth) * 40; // ancho estimado
                int height = depth * 80; // alto estimado
                panelDibujo.AutoScrollMinSize = new Size(width, height);

                Point origin = panelDibujo.AutoScrollPosition;
                DrawNode(e.Graphics, avl.Root, origin.X + width / 2, origin.Y + 30, width / 4);
            }
        }

        private void DrawNode(Graphics g, AVLNode node, int x, int y, int offsetX)
        {
            if (node == null) return;

            int radius = 20;
            Font font = new Font("Arial", 10);
            Brush brush = Brushes.LightGreen;
            Pen pen = Pens.Black;

            // Dibujar nodo
            g.FillEllipse(brush, x - radius, y - radius, radius * 2, radius * 2);
            g.DrawEllipse(pen, x - radius, y - radius, radius * 2, radius * 2);

            // Dibujar valor
            SizeF size = g.MeasureString(node.Value.ToString(), font);
            g.DrawString(node.Value.ToString(), font, Brushes.Black,
                x - size.Width / 2, y - size.Height / 2);

            // Dibujar hijos
            if (node.Left != null)
            {
                g.DrawLine(pen, x, y + radius, x - offsetX, y + 70 - radius);
                DrawNode(g, node.Left, x - offsetX, y + 70, offsetX / 2);
            }
            if (node.Right != null)
            {
                g.DrawLine(pen, x, y + radius, x + offsetX, y + 70 - radius);
                DrawNode(g, node.Right, x + offsetX, y + 70, offsetX / 2);
            }
        }

        // Eventos RadioButtons
        private void rbtnPreOrden_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPreOrden.Checked)
                txtResultado.Text = avl.PreOrder();
        }

        private void rbtnEnOrden_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEnOrden.Checked)
                txtResultado.Text = avl.InOrder();
        }

        private void rbtnPostOrden_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPostOrden.Checked)
                txtResultado.Text = avl.PostOrder();
        }
    }

    public class AVLNode
    {
        public int Value;
        public AVLNode Left;
        public AVLNode Right;
        public int Height;

        public AVLNode(int value)
        {
            Value = value;
            Height = 1;
        }
    }

    public class AVLTree
    {
        public AVLNode Root;

        public void Insert(int value)
        {
            Root = Insert(Root, value);
        }

        private AVLNode Insert(AVLNode node, int value)
        {
            if (node == null) return new AVLNode(value);

            if (value < node.Value)
                node.Left = Insert(node.Left, value);
            else if (value > node.Value)
                node.Right = Insert(node.Right, value);
            else
                return node; // duplicados no permitidos

            UpdateHeight(node);
            return Balance(node);
        }

        public void Delete(int value)
        {
            Root = Delete(Root, value);
        }

        private AVLNode Delete(AVLNode node, int value)
        {
            if (node == null) return null;

            if (value < node.Value)
                node.Left = Delete(node.Left, value);
            else if (value > node.Value)
                node.Right = Delete(node.Right, value);
            else
            {
                if (node.Left == null) return node.Right;
                if (node.Right == null) return node.Left;

                AVLNode min = MinValueNode(node.Right);
                node.Value = min.Value;
                node.Right = Delete(node.Right, min.Value);
            }

            UpdateHeight(node);
            return Balance(node);
        }

        private AVLNode MinValueNode(AVLNode node)
        {
            while (node.Left != null) node = node.Left;
            return node;
        }

        public bool Search(int value)
        {
            return Search(Root, value);
        }

        private bool Search(AVLNode node, int value)
        {
            if (node == null) return false;
            if (value == node.Value) return true;
            return value < node.Value ? Search(node.Left, value) : Search(node.Right, value);
        }

        public string InOrder()
        {
            List<int> values = new List<int>();
            InOrder(Root, values);
            return string.Join(", ", values);
        }

        private void InOrder(AVLNode node, List<int> values)
        {
            if (node == null) return;
            InOrder(node.Left, values);
            values.Add(node.Value);
            InOrder(node.Right, values);
        }

        public string PreOrder()
        {
            List<int> values = new List<int>();
            PreOrder(Root, values);
            return string.Join(", ", values);
        }

        private void PreOrder(AVLNode node, List<int> values)
        {
            if (node == null) return;
            values.Add(node.Value);
            PreOrder(node.Left, values);
            PreOrder(node.Right, values);
        }

        public string PostOrder()
        {
            List<int> values = new List<int>();
            PostOrder(Root, values);
            return string.Join(", ", values);
        }

        private void PostOrder(AVLNode node, List<int> values)
        {
            if (node == null) return;
            PostOrder(node.Left, values);
            PostOrder(node.Right, values);
            values.Add(node.Value);
        }

        private int Height(AVLNode node) => node?.Height ?? 0;

        private void UpdateHeight(AVLNode node)
        {
            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));
        }

        private int GetBalance(AVLNode node)
        {
            return node == null ? 0 : Height(node.Left) - Height(node.Right);
        }

        private AVLNode Balance(AVLNode node)
        {
            int balance = GetBalance(node);

            if (balance > 1 && GetBalance(node.Left) >= 0)
                return RightRotate(node);
            if (balance > 1 && GetBalance(node.Left) < 0)
            {
                node.Left = LeftRotate(node.Left);
                return RightRotate(node);
            }
            if (balance < -1 && GetBalance(node.Right) <= 0)
                return LeftRotate(node);
            if (balance < -1 && GetBalance(node.Right) > 0)
            {
                node.Right = RightRotate(node.Right);
                return LeftRotate(node);
            }

            return node;
        }

        private AVLNode RightRotate(AVLNode y)
        {
            AVLNode x = y.Left;
            AVLNode T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            UpdateHeight(y);
            UpdateHeight(x);

            return x;
        }
        private AVLNode LeftRotate(AVLNode x)
        {
            AVLNode y = x.Right;
            AVLNode T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            UpdateHeight(x);
            UpdateHeight(y);

            return y;
        }
        public int GetDepth()
        {
            return GetDepth(Root);
        }

        private int GetDepth(AVLNode node)
        {
            if (node == null) return 0;
            return 1 + Math.Max(GetDepth(node.Left), GetDepth(node.Right));
        }
    }
}
