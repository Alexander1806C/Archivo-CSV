namespace Archivo_CSV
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
            btnGuardar = new Button();
            btnLeer = new Button();
            dgvDatos = new DataGridView();
            btnModificarArchivo = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(163, 293);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLeer
            // 
            btnLeer.Location = new Point(355, 293);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(75, 23);
            btnLeer.TabIndex = 1;
            btnLeer.Text = "Leer";
            btnLeer.UseVisualStyleBackColor = true;
            btnLeer.Click += btnLeer_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(96, 12);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Size = new Size(519, 259);
            dgvDatos.TabIndex = 2;
            // 
            // btnModificarArchivo
            // 
            btnModificarArchivo.Location = new Point(263, 293);
            btnModificarArchivo.Name = "btnModificarArchivo";
            btnModificarArchivo.Size = new Size(75, 23);
            btnModificarArchivo.TabIndex = 3;
            btnModificarArchivo.Text = "Modificar";
            btnModificarArchivo.UseVisualStyleBackColor = true;
            btnModificarArchivo.Click += btnModificarArchivo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(456, 293);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(101, 23);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "EliminarArchivo";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminarArchivo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificarArchivo);
            Controls.Add(dgvDatos);
            Controls.Add(btnLeer);
            Controls.Add(btnGuardar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnGuardar;
        private Button btnLeer;
        private DataGridView dgvDatos;
        private Button btnModificarArchivo;
        private Button btnEliminar;
    }
}
