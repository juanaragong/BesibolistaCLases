namespace BesibolistaCLases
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
            groupBox1 = new GroupBox();
            txtnumHits = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Nombre = new Label();
            cbPosiciones = new ComboBox();
            txtVecesBat = new TextBox();
            txtnumJersey = new TextBox();
            txtNombre = new TextBox();
            button1 = new Button();
            lsvDatos = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtnumHits);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(Nombre);
            groupBox1.Controls.Add(cbPosiciones);
            groupBox1.Controls.Add(txtVecesBat);
            groupBox1.Controls.Add(txtnumJersey);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Location = new Point(40, 54);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(404, 404);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Beisbolista";
            // 
            // txtnumHits
            // 
            txtnumHits.Location = new Point(149, 262);
            txtnumHits.Name = "txtnumHits";
            txtnumHits.Size = new Size(150, 31);
            txtnumHits.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 268);
            label4.Name = "label4";
            label4.Size = new Size(114, 25);
            label4.TabIndex = 10;
            label4.Text = "Numero HIts";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 216);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 9;
            label3.Text = "Veces Bat";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 178);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 8;
            label2.Text = "Jersey";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 121);
            label1.Name = "label1";
            label1.Size = new Size(94, 25);
            label1.TabIndex = 7;
            label1.Text = "Posiciones";
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.Location = new Point(19, 57);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(78, 25);
            Nombre.TabIndex = 6;
            Nombre.Text = "Nombre";
            // 
            // cbPosiciones
            // 
            cbPosiciones.FormattingEnabled = true;
            cbPosiciones.Items.AddRange(new object[] { "Jardinero Derecho", "Jardinero Izquierdo", "Short Stop" });
            cbPosiciones.Location = new Point(126, 113);
            cbPosiciones.Name = "cbPosiciones";
            cbPosiciones.Size = new Size(182, 33);
            cbPosiciones.TabIndex = 5;
            cbPosiciones.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // txtVecesBat
            // 
            txtVecesBat.Location = new Point(126, 210);
            txtVecesBat.Name = "txtVecesBat";
            txtVecesBat.Size = new Size(150, 31);
            txtVecesBat.TabIndex = 2;
            // 
            // txtnumJersey
            // 
            txtnumJersey.Location = new Point(126, 162);
            txtnumJersey.Name = "txtnumJersey";
            txtnumJersey.Size = new Size(150, 31);
            txtnumJersey.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(126, 57);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(470, 87);
            button1.Name = "button1";
            button1.Size = new Size(143, 55);
            button1.TabIndex = 1;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lsvDatos
            // 
            lsvDatos.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            lsvDatos.GridLines = true;
            lsvDatos.Location = new Point(40, 489);
            lsvDatos.Name = "lsvDatos";
            lsvDatos.Size = new Size(700, 146);
            lsvDatos.TabIndex = 2;
            lsvDatos.UseCompatibleStateImageBehavior = false;
            lsvDatos.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Nombre Beisbolista";
            columnHeader1.Width = 180;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Posicion";
            columnHeader2.Width = 160;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Jersey";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Porcentaje Bateo";
            columnHeader4.Width = 200;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 850);
            Controls.Add(lsvDatos);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox txtVecesBat;
        private TextBox txtnumJersey;
        private TextBox txtNombre;
        private ComboBox cbPosiciones;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label Nombre;
        private Button button1;
        private TextBox txtnumHits;
        private ListView lsvDatos;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
    }
}
