using System;
using System.Data;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetWinFormsC_
{
    public class DatabaseHelper
    {
        private string sqlString = "Server=192.168.1.16,1433;Database=VetDB;User Id=sa;Password=TuPasswordSeguro123!;Encrypt=False;";
        private string mariaString = "Server=192.168.1.16;Port=3307;Database=VetDB;Uid=root;Pwd=TuPasswordSeguro123!;";

        public DataTable GetTableSQL(string query)
        {
            using (SqlConnection conn = new SqlConnection(sqlString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void ExecuteSQL(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(sqlString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // Error 547 es el código de SQL Server para Llaves Foráneas
                    if (ex.Number == 547)
                    {
                        MessageBox.Show("¡Ups! El ID que pusiste en 'Relacionado' o 'ID' no existe en la base de datos. Por favor, verifica los datos e intenta de nuevo.",
                                        "Dato no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Error de SQL: " + ex.Message);
                    }
                }
            }
            //using (SqlConnection conn = new SqlConnection(sqlString))
            //{
            //    try
            //    {
            //        SqlCommand cmd = new SqlCommand(query, conn);
            //        if (parameters != null) cmd.Parameters.AddRange(parameters);
            //        conn.Open();
            //        cmd.ExecuteNonQuery();
            //    }
            //    catch (SqlException ex)
            //    {
            //        // Error 547: Conflicto de llave foránea (padre no existe o tiene hijos)
            //        if (ex.Number == 547)
            //            MessageBox.Show("Operación inválida: El ID relacionado no existe o este registro tiene dependencias.", "Error de Integridad");
            //        else
            //            MessageBox.Show("Error de SQL: " + ex.Message);
            //    }
            //}
        }

        public DataTable GetTableMaria(string query)
        {
            using (MySqlConnection conn = new MySqlConnection(mariaString))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void ExecuteMaria(string query, MySqlParameter[] parameters = null)
        {
            using (MySqlConnection conn = new MySqlConnection(mariaString))
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (MySqlException ex)
                {
                    // Código 1451/1452: Errores de llave foránea en MariaDB
                    if (ex.Number == 1451 || ex.Number == 1452)
                        MessageBox.Show("Operación inválida en MariaDB: Conflicto de llaves foráneas.", "Error de Integridad");
                    else
                        MessageBox.Show("Error de MariaDB: " + ex.Message);
                }
            }
        }
    }
}
