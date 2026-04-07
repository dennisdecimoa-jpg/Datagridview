namespace Datagridview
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtproducto = new TextBox();
            txtcodigo = new TextBox();
            txtprecio = new TextBox();
            txtcantidad = new TextBox();
            dgvproductos = new DataGridView();
            btnagregar = new Button();
            btnlimpiar = new Button();
            btneliminar = new Button();
            btsalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvproductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 44);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 117);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 1;
            label2.Text = "Precio";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(225, 44);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 2;
            label3.Text = "Producto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(225, 114);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 3;
            label4.Text = "Cantidad";
            // 
            // txtproducto
            // 
            txtproducto.Location = new Point(287, 41);
            txtproducto.Name = "txtproducto";
            txtproducto.Size = new Size(105, 23);
            txtproducto.TabIndex = 4;
            // 
            // txtcodigo
            // 
            txtcodigo.Location = new Point(80, 41);
            txtcodigo.Name = "txtcodigo";
            txtcodigo.Size = new Size(105, 23);
            txtcodigo.TabIndex = 5;
            // 
            // txtprecio
            // 
            txtprecio.Location = new Point(80, 114);
            txtprecio.Name = "txtprecio";
            txtprecio.Size = new Size(105, 23);
            txtprecio.TabIndex = 6;
            // 
            // txtcantidad
            // 
            txtcantidad.Location = new Point(287, 111);
            txtcantidad.Name = "txtcantidad";
            txtcantidad.Size = new Size(105, 23);
            txtcantidad.TabIndex = 7;
            // 
            // dgvproductos
            // 
            dgvproductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvproductos.Location = new Point(12, 163);
            dgvproductos.Name = "dgvproductos";
            dgvproductos.Size = new Size(469, 71);
            dgvproductos.TabIndex = 8;
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(36, 276);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(73, 35);
            btnagregar.TabIndex = 9;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click;
            // 
            // btnlimpiar
            // 
            btnlimpiar.Location = new Point(130, 276);
            btnlimpiar.Name = "btnlimpiar";
            btnlimpiar.Size = new Size(73, 35);
            btnlimpiar.TabIndex = 10;
            btnlimpiar.Text = "Limpiar";
            btnlimpiar.UseVisualStyleBackColor = true;
            btnlimpiar.Click += btnlimpiar_Click;
            // 
            // btneliminar
            // 
            btneliminar.Location = new Point(226, 276);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(73, 35);
            btneliminar.TabIndex = 11;
            btneliminar.Text = "Eliminar";
            btneliminar.UseVisualStyleBackColor = true;
            btneliminar.Click += btneliminar_Click;
            // 
            // btsalir
            // 
            btsalir.Location = new Point(319, 276);
            btsalir.Name = "btsalir";
            btsalir.Size = new Size(73, 35);
            btsalir.TabIndex = 12;
            btsalir.Text = "Salir";
            btsalir.UseVisualStyleBackColor = true;
            btsalir.Click += btsalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(493, 348);
            Controls.Add(btsalir);
            Controls.Add(btneliminar);
            Controls.Add(btnlimpiar);
            Controls.Add(btnagregar);
            Controls.Add(dgvproductos);
            Controls.Add(txtcantidad);
            Controls.Add(txtprecio);
            Controls.Add(txtcodigo);
            Controls.Add(txtproducto);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uso de Datagridview";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvproductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtproducto;
        private TextBox txtcodigo;
        private TextBox txtprecio;
        private TextBox txtcantidad;
        private DataGridView dgvproductos;
        private Button btnagregar;
        private Button btnlimpiar;
        private Button btneliminar;
        private Button btsalir;
    }
}
