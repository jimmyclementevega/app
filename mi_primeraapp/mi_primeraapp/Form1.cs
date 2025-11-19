using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mi_primeraapp
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnmostrar_Click(object sender, EventArgs e)
        {
            string nombre = "";
            nombre = txtnom.Text;
            nombre = txtesp.Text;
            nombre = txtap.Text;
            string nombre_completo = nombre + "" + Lblespecialidad;
            MessageBox.Show(nombre_completo, "matricula");
        }
    }
}
