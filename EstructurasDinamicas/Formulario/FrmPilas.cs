using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstructurasDinamicas.Formulario
{
    public partial class FrmPilas : Form
    {
        Stack<int> pila = new Stack<int>();
        public FrmPilas()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int elemento = int.Parse(tbNumero.Text);
            pila.Push(elemento); //Agregar un elemento a la pila

            lblPila.Text = MostrarElementos();
        }

        private string MostrarElementos()
        {
            string msn = "";

            foreach (int i in pila)
            {
                msn += " " + i.ToString() + " |";
            }
            return msn;
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                pila.Pop();
                lblPila.Text = MostrarElementos();
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Estimado usuario, no se puede eliminar elementos, porque la pila esta vacía.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"El útlimo número ingresado es: {pila.Peek()}");
        }

    }

}
