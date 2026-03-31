using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace Sistema_Pedidos
{
    public partial class Formlogin : Form
    {
        private string connectionstring = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SistemaPedidos;Integrated Security=True";
        public Formlogin()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            ValidarDados();
            
        }

        private void ValidarDados()
        {
            if (txtEmail.Text == "" || txtSenha.Text == "")
            {
                MessageBox.Show("Preencha os campos para continuar");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "SELECT COUNT(1) FROM Usuarios WHERE Email=@Email AND Senha=@Senha";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Senha", txtSenha.Text);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    if (count == 1)
                    {
                        MessageBox.Show("Login bem-sucedido!");
                        forminicial formInicial = new forminicial();
                        formInicial.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Email ou senha incorretos.");
                    }
                }
                
            }
            
                
        }
    }
}
