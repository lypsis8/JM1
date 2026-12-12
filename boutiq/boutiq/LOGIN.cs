using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace boutiq
{
    public partial class LOGIN : Form
    {
        public LOGIN()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        
            this.AcceptButton = button1;
        }
        public class ConexionBD
        {
            public static MySqlConnection Conectar()
            {
                string cadena = "server=localhost; database=juan; user=root; password=luis;";
                MySqlConnection conexion = new MySqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
        }

        private void LOGIN_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void ValidarLogin()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"SELECT nombre, tipo
                               FROM usuarios
                               WHERE contraseña=@contra
                               LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@contra", textBox1.Text.Trim());

                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Form1 frm = new Form1();

                    frm.NombreUsuario = dr["nombre"].ToString();
                    frm.TipoUsuario = dr["tipo"].ToString();

                    this.Hide();
                    frm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta.");
                    textBox1.Clear();
                    textBox1.Focus();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ValidarLogin();
        }

        private void button1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void button1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;

                ValidarLogin();
            }
        }
    }
}

