using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace VetWinFormsC_
{
    public partial class Form1 : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        int idSeleccionado = -1;
        string valorCeldaOriginal = "";
        string nombreColumnaID = "";
        public Form1()
        {
            InitializeComponent();
            LoadTableNames();
        }
        private void LoadTableNames()
        {
            // Agregamos manualmente las tablas que ya creamos
            cmbTables.Items.Clear();
            cmbTables.Items.Add("Owners");
            cmbTables.Items.Add("Species");
            cmbTables.Items.Add("Pets");
            cmbTables.Items.Add("Veterinarians");
            cmbTables.Items.Add("Appointments");
            cmbTables.SelectedIndex = 0; // Seleccionar la primera por defecto
        }


        private void btnLoadData_Click(object sender, EventArgs e)
        {
            try
            {
                string table = cmbTables.SelectedItem.ToString();
                string query = $"SELECT * FROM {table}";

                if (cmbDatabase.Text == "SQL Server")
                    dgvData.DataSource = db.GetTableSQL(query);
                else
                    dgvData.DataSource = db.GetTableMaria(query);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                string table = cmbTables.Text;
                string query = "";

                // Usamos un switch para adaptar la consulta a la tabla seleccionada
                switch (table)
                {
                    case "Pets":
                        // Corregido: 'name' en lugar de 'petName'
                        query = "INSERT INTO Pets (idSpecies, name, idOwner) VALUES (@idSpec, @val, @idOwn)";

                        if (cmbDatabase.Text == "SQL Server")
                        {
                            SqlParameter[] p = {
                        new SqlParameter("@val", txtInput.Text),        // Nombre: Firulais
                        new SqlParameter("@idOwn", txtIdRelacionado.Text), // idOwner: 5
                        new SqlParameter("@idSpec", txtID.Text)         // idSpecies: 1
                    };
                            db.ExecuteSQL(query, p);
                        }
                        else
                        {
                            MySqlParameter[] p = {
                        new MySqlParameter("@val", txtInput.Text),
                        new MySqlParameter("@idOwn", txtIdRelacionado.Text),
                        new MySqlParameter("@idSpec", txtID.Text)
                    };
                            db.ExecuteMaria(query, p);
                        }
                        break;

                    case "Species":
                        query = "INSERT INTO Species (speciesName) VALUES (@val)";
                        if (cmbDatabase.Text == "SQL Server")
                            db.ExecuteSQL(query, new SqlParameter[] { new SqlParameter("@val", txtInput.Text) });
                        else
                            db.ExecuteMaria(query, new MySqlParameter[] { new MySqlParameter("@val", txtInput.Text) });
                        break;

                    case "Owners":
                        query = "INSERT INTO Owners (fullName) VALUES (@val)";
                        if (cmbDatabase.Text == "SQL Server")
                            db.ExecuteSQL(query, new SqlParameter[] { new SqlParameter("@val", txtInput.Text) });
                        else
                            db.ExecuteMaria(query, new MySqlParameter[] { new MySqlParameter("@val", txtInput.Text) });
                        break;
                }

                btnLoadData_Click(null, null); // Refrescar el DataGridView
                txtInput.Clear();
                txtIdRelacionado.Clear();
                txtID.Clear();
                MessageBox.Show("Registro insertado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1) return;

            string table = cmbTables.Text;
            string columnToEdit = dgvData.CurrentCell.OwningColumn.Name;
            string query = $"UPDATE {table} SET {columnToEdit} = @val WHERE {nombreColumnaID} = @id";

            if (cmbDatabase.Text == "SQL Server")
            {
                SqlParameter[] p = { new SqlParameter("@val", txtInput.Text), new SqlParameter("@id", idSeleccionado) };
                db.ExecuteSQL(query, p);
            }
            else
            {
                MySqlParameter[] p = { new MySqlParameter("@val", txtInput.Text), new MySqlParameter("@id", idSeleccionado) };
                db.ExecuteMaria(query, p);
            }
            btnLoadData_Click(null, null);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1) { MessageBox.Show("Selecciona una fila"); return; }

            string query = $"DELETE FROM {cmbTables.Text} WHERE {nombreColumnaID} = @id";

            if (cmbDatabase.Text == "SQL Server")
                db.ExecuteSQL(query, new SqlParameter[] { new SqlParameter("@id", idSeleccionado) });
            else
                db.ExecuteMaria(query, new MySqlParameter[] { new MySqlParameter("@id", idSeleccionado) });

            btnLoadData_Click(null, null);
            idSeleccionado = -1;
            txtInput.Clear();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Esta línea es la clave: evita que el programa truene si das clic 
            // en los encabezados (fila -1) o en la fila vacía nueva
            if (e.RowIndex >= 0 && dgvData.Rows[e.RowIndex].Cells[0].Value != DBNull.Value)
            {
                try
                {
                    // 1. Nombre de la columna del ID (siempre la primera)
                    nombreColumnaID = dgvData.Columns[0].Name;

                    // 2. Guardamos el ID de la fila seleccionada
                    idSeleccionado = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells[0].Value);

                    // 3. Pasamos el valor de la celda al TextBox para editarlo
                    if (dgvData.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                    {
                        txtInput.Text = dgvData.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                    }

                    // Feedback en el título de la ventana
                    this.Text = $"Seleccionado ID: {idSeleccionado}";
                }
                catch (Exception ex)
                {
                    // Si algo falla, que no se cierre el programa
                    Console.WriteLine("Error al seleccionar: " + ex.Message);
                }
            }
        }
        
    }
}
