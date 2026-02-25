using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CsvHelper;
using CsvHelper.Configuration;

namespace Archivo_CSV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string rutaActual = "";
        private class StudentRecord
        {
            public string Id { get; set; }
            public string Nombre { get; set; }
            public string Edad { get; set; }
        }

        private void GuardarCSV_WithCsvHelper(string ruta)
        {
            try
            {
                using (var sw = new StreamWriter(ruta, false, Encoding.UTF8))
                using (var csv = new CsvWriter(sw, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true }))
                {
                    csv.WriteHeader<StudentRecord>();
                    csv.NextRecord();
                    foreach (DataGridViewRow fila in dgvDatos.Rows)
                    {
                        if (!fila.IsNewRow)
                        {
                            var rec = new StudentRecord
                            {
                                Id = fila.Cells[0].Value?.ToString() ?? string.Empty,
                                Nombre = fila.Cells[1].Value?.ToString() ?? string.Empty,
                                Edad = fila.Cells[2].Value?.ToString() ?? string.Empty
                            };
                            csv.WriteRecord(rec);
                            csv.NextRecord();
                        }
                    }
                }
                MessageBox.Show("Archivo guardado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}");
            }
        }

        private void LeerCSV_WithCsvHelper(string ruta)
        {
            try
            {
                using (var sr = new StreamReader(ruta, Encoding.UTF8))
                using (var csv = new CsvReader(sr, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true }))
                {
                    var records = csv.GetRecords<StudentRecord>();
                    dgvDatos.Rows.Clear();
                    foreach (var r in records)
                    {
                        dgvDatos.Rows.Add(r.Id, r.Nombre, r.Edad);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer: {ex.Message}");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.FileName = "alumnos.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    GuardarCSV_WithCsvHelper(sfd.FileName);
                }
               
                dgvDatos.Rows.Clear();



            }
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    rutaActual = ofd.FileName; 
                    LeerCSV_WithCsvHelper(rutaActual);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvDatos.ColumnCount = 3;

            dgvDatos.Columns[0].Name = "Id";
            dgvDatos.Columns[1].Name = "Nombre";
            dgvDatos.Columns[2].Name = "Edad";
          
        }

        private void btnEliminarArchivo_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (File.Exists(ofd.FileName))
                    {
                        DialogResult resultado = MessageBox.Show(
                            "¿Estás seguro de eliminar el archivo?",
                            "Confirmar eliminación",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (resultado == DialogResult.Yes)
                        {
                            File.Delete(ofd.FileName);
                            MessageBox.Show("Archivo eliminado correctamente");

                            dgvDatos.Rows.Clear(); // Limpia la tabla
                        }
                    }
                    else
                    {
                        MessageBox.Show("El archivo no existe");
                    }
                }
            }
        }
        private void btnModificarArchivo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaActual))
            {
                MessageBox.Show("Primero debes cargar un archivo");
                return;
            }

            GuardarCSV_WithCsvHelper(rutaActual);
            MessageBox.Show("Archivo modificado correctamente");
        }


    }
}
