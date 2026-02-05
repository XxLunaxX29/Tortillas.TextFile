using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TextFileControl
{
    public partial class Form1 : Form
    {
        private List<string[]> csvData;
        private string[] headers;
        private int selectedRowIndex = -1;
        



        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();


            // Suscribir eventos aquí (no modificar el Designer)
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            btnActualizar.Click += BtnActualizar_Click;
            btnAgregar.Click += BtnAgregar_Click;
            btnEliminar.Click += BtnEliminar_Click;
        }

        private void ConfigurarDataGridView()
        {
            // Habilitar modo virtual para mejor rendimiento
            dataGridView1.VirtualMode = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            // Selección por fila completa para facilitar la edición
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            // Optimizaciones de rendimiento
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Eventos del modo virtual
            dataGridView1.CellValueNeeded += DataGridView1_CellValueNeeded;

            // Configuración del grid de edición (una sola fila)
            dataGridView2.ReadOnly = false;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void CargarCSV(string rutaArchivo)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                //Leer la primera línea 
                string? firstLine = File.ReadLines(rutaArchivo).FirstOrDefault();

                // Validar si el archivo está vacío
                if (string.IsNullOrEmpty(firstLine))
                {
                    MessageBox.Show("El archivo está vacío.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                headers = firstLine.Split(',');

                // Leer todas las líneas del CSV
                csvData = File.ReadAllLines(rutaArchivo)
                              .Skip(1) // Saltar encabezado
                              .Select(line => line.Split(','))
                              .ToList();

                // Configurar columnas (ajustar según tu CSV)
                dataGridView1.Columns.Clear();

                for (int i = 0; i < headers.Length; i++)
                {
                    dataGridView1.Columns.Add($"Column{i}", headers[i]);
                }

                // Establecer número de filas
                dataGridView1.RowCount = csvData.Count;

                // Preparar grid de edición con las mismas columnas
                dataGridView2.Columns.Clear();
                for (int i = 0; i < headers.Length; i++)
                {
                    dataGridView2.Columns.Add($"EditCol{i}", headers[i]);
                }
                dataGridView2.RowCount = 1; // una fila para editar

                selectedRowIndex = -1;
                dataGridView1.ClearSelection();

                MessageBox.Show($"Se cargaron {csvData.Count:N0} registros exitosamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el archivo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void DataGridView1_CellValueNeeded(object sender,
            DataGridViewCellValueEventArgs e)
        {
            // Solo proporcionar datos cuando se necesiten (virtualización)
            if (csvData != null && e.RowIndex < csvData.Count)
            {
                var row = csvData[e.RowIndex];
                if (e.ColumnIndex < row.Length)
                {
                    e.Value = row[e.ColumnIndex];
                }
            }
        }

        private void DataGridView1_SelectionChanged(object? sender, EventArgs e)
        {
            if (csvData == null)
            {
                selectedRowIndex = -1;
                return;
            }

            // Guardar edición pendiente de la fila previamente seleccionada
            if (selectedRowIndex >= 0 && selectedRowIndex < csvData.Count)
            {
                SaveEditorToCsvData(selectedRowIndex);
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                selectedRowIndex = -1;
                return;
            }

            var sel = dataGridView1.SelectedRows[0];
            int rowIndex = sel.Index;
            if (rowIndex < 0 || rowIndex >= csvData.Count)
            {
                selectedRowIndex = -1;
                return;
            }

            selectedRowIndex = rowIndex;
            LoadRowIntoEditor(csvData[rowIndex]);
        }

        private void LoadRowIntoEditor(string[] row)
        {
            // Asegurar columnas coinciden
            int colCount = Math.Min(row.Length, dataGridView2.ColumnCount);

            // Limpiar celdas restantes si hay menos columnas
            for (int i = 0; i < dataGridView2.ColumnCount; i++)
            {
                dataGridView2.Rows[0].Cells[i].Value = i < colCount ? row[i] : string.Empty;
            }
        }

        private void ClearEditor()
        {
            if (dataGridView2.ColumnCount == 0) return;
            for (int i = 0; i < dataGridView2.ColumnCount; i++)
            {
                dataGridView2.Rows[0].Cells[i].Value = string.Empty;
            }
        }

        private void SaveEditorToCsvData(int rowIndex)
        {
            if (csvData == null || headers == null) return;
            if (rowIndex < 0 || rowIndex >= csvData.Count) return;

            // Asegurar que se confirmen los cambios en el DataGridView de edición
            try
            {
                // Finaliza edición en curso y forzar commit
                dataGridView2.EndEdit();
                dataGridView2.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
            catch
            {
                // Ignorar errores de commit; se seguirá intentando guardar valores actuales de celdas
            }

            var newRow = new string[headers.Length];
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = dataGridView2.Rows[0].Cells[i];
                newRow[i] = cell?.Value?.ToString() ?? string.Empty;
            }

            csvData[rowIndex] = newRow;

            // Refrescar fila en el DataGridView virtual
            dataGridView1.InvalidateRow(rowIndex);
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            if (headers == null)
            {
                MessageBox.Show("Carga primero un archivo CSV antes de agregar filas.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Guardar edición pendiente
            if (selectedRowIndex >= 0 && selectedRowIndex < (csvData?.Count ?? 0))
            {
                SaveEditorToCsvData(selectedRowIndex);
            }

            // Crear fila vacía
            var newRow = new string[headers.Length];
            for (int i = 0; i < headers.Length; i++) newRow[i] = string.Empty;

            if (csvData == null) csvData = new List<string[]>();
            csvData.Add(newRow);

            // Actualizar DataGridView virtual
            dataGridView1.RowCount = csvData.Count;

            int newIndex = csvData.Count - 1;

            // Seleccionar la nueva fila
            dataGridView1.ClearSelection();
            if (newIndex < dataGridView1.Rows.Count)
            {
                dataGridView1.Rows[newIndex].Selected = true;
                dataGridView1.FirstDisplayedScrollingRowIndex = Math.Max(0, newIndex - 3);
            }

            selectedRowIndex = newIndex;
            LoadRowIntoEditor(newRow);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell == null)
            {
                MessageBox.Show("No hay ninguna fila seleccionada.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = dataGridView1.CurrentCell.RowIndex;

            if (csvData == null || rowIndex < 0 || rowIndex >= csvData.Count)
            {
                MessageBox.Show("No hay datos para eliminar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("¿Estás seguro de eliminar este registro?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            selectedRowIndex = -1; // muy importante

            csvData.RemoveAt(rowIndex);

            dataGridView1.RowCount = csvData.Count;

            if (csvData.Count > 0)
            {
                int newIndex = Math.Min(rowIndex, csvData.Count - 1);
                dataGridView1.CurrentCell = dataGridView1.Rows[newIndex].Cells[0];
            }

            dataGridView1.Invalidate();

            MessageBox.Show("Registro eliminado.", "Listo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnActualizar_Click(object? sender, EventArgs e)
        {
            if (csvData == null)
            {
                MessageBox.Show("No hay datos para guardar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Guardar edición actual de la fila seleccionada (si hay)
            if (selectedRowIndex >= 0 && selectedRowIndex < csvData.Count)
            {
                SaveEditorToCsvData(selectedRowIndex);
            }

            // Preguntar dónde guardar el nuevo archivo
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivos CSV|*.csv|Todos los archivos|*.*";
                sfd.FileName = "updated.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Cursor = Cursors.WaitCursor;
                        // Construir líneas (primera línea: encabezado)
                        var lines = new List<string>
                        {
                            string.Join(",", headers)
                        };

                        // Añadir todas las filas
                        lines.AddRange(csvData.Select(r => string.Join(",", r)));

                        File.WriteAllLines(sfd.FileName, lines);
                        MessageBox.Show("Archivo guardado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al guardar el archivo: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                    }
                }
            }
        }

        private void LoadFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archivos CSV|*.csv|Todos los archivos|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    CargarCSV(ofd.FileName);
                }
            }
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            LoadFile();
        }
    }
}
