using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace ChatSimple.Clases
{
    internal class Datos
    {
        string cadenaConexion = "server=localhost; database=chat; user=Luis; pwd=JoseLuis";
        MySqlConnection conexion;

        private void conectar()
        {
            try
            {
                conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void desconectar()
        {
            try
            {
                if (conexion != null)
                    conexion.Close();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public DataSet ejecutarComando(string comando)
        {
            try
            {
                conectar();
                MySqlDataAdapter da = new MySqlDataAdapter(comando, conexion);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                desconectar();
            }
        }

        public bool ejecutarcomando(string comando)
        {
            try
            {
                conectar();
                MySqlCommand cmd = new MySqlCommand(comando, conexion);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error SQL: " + ex.Message + "\n\nComando: " + comando);
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                desconectar();
            }
        }
    }
}