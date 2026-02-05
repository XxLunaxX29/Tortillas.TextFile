namespace TextFileControl
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnLoadFile = new Button();
            btnActualizar = new Button();
            dataGridView2 = new DataGridView();
            btnAgregar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 34);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(713, 412);
            dataGridView1.TabIndex = 0;
            // 
            // btnLoadFile
            // 
            btnLoadFile.Location = new Point(0, -1);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(713, 29);
            btnLoadFile.TabIndex = 1;
            btnLoadFile.Text = "Load File";
            btnLoadFile.UseVisualStyleBackColor = true;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(738, -1);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(368, 29);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar (Guardar a archivo)";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(738, 34);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(383, 149);
            dataGridView2.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(738, 252);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(178, 29);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar fila";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(929, 252);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(177, 29);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar fila seleccionada";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1133, 495);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(dataGridView2);
            Controls.Add(btnActualizar);
            Controls.Add(btnLoadFile);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnLoadFile;
        private Button btnActualizar;
        private DataGridView dataGridView2;
        private Button btnAgregar;
        private Button btnEliminar;
    }
}
