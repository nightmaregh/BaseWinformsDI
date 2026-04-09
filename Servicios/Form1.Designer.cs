namespace BaseWinformsDI.Servicios
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnActualizar = new Button();
            txtId = new TextBox();
            txtDescripcion = new TextBox();
            txtObservacion = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(95, 188);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(576, 185);
            dataGridView1.TabIndex = 0;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(553, 115);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(115, 37);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "button1";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(269, 29);
            txtId.Name = "txtId";
            txtId.Size = new Size(142, 27);
            txtId.TabIndex = 2;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(268, 71);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(147, 27);
            txtDescripcion.TabIndex = 3;
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(272, 112);
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(144, 27);
            txtObservacion.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtObservacion);
            Controls.Add(txtDescripcion);
            Controls.Add(txtId);
            Controls.Add(btnActualizar);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnActualizar;
        private TextBox txtId;
        private TextBox txtDescripcion;
        private TextBox txtObservacion;
    }
}