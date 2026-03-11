using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace GestionOdontoMesLGForm
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            string conexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            SqlConnection cn = new SqlConnection(conexion);

            cn.Open();
            MessageBox.Show("Conectado a la base de datos");
            cn.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
