using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RepasoArbol
{
    public partial class Form1 : MetroFramework.Forms.MetroForm
    {
        public Form1()
        {
            InitializeComponent();
            // Activa el modo de dibujo personalizado
            tvArbol.DrawMode = TreeViewDrawMode.OwnerDrawAll;
            // Asocia el evento para dibujar los nodos
            tvArbol.DrawNode += TvArbol_DrawNode;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (tvArbol.SelectedNode != null)
                tvArbol.SelectedNode.Nodes.Add(tbElemento.Text);
            else
                tvArbol.Nodes.Add(tbElemento.Text);

            tbElemento.Clear();
        }

        private void TvArbol_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Node == tvArbol.SelectedNode)
            {
                e.Graphics.FillRectangle(Brushes.Green, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, tvArbol.Font, e.Bounds, Color.White);
            }
            else
            {
                e.DrawDefault = true;
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            // Verifica si hay un nodo seleccionado
            if (tvArbol.SelectedNode != null)
            {
                tvArbol.SelectedNode.Remove();
            }
            else
            {
                MessageBox.Show("Selecciona un nodo para borrar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
