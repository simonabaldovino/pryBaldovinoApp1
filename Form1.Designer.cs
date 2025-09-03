namespace pryBaldovinoApp1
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
            lblCodigo = new Label();
            lblCategoria = new Label();
            lblStock = new Label();
            label3 = new Label();
            lblDescripcion = new Label();
            lblNombre = new Label();
            txtCodigo = new TextBox();
            txtCategoria = new TextBox();
            txtStock = new TextBox();
            txtPrecio = new TextBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            btnAceptar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo.Location = new Point(60, 47);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(81, 25);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código: ";
            lblCodigo.UseWaitCursor = true;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoria.Location = new Point(60, 353);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(96, 25);
            lblCategoria.TabIndex = 1;
            lblCategoria.Text = "Categoría:";
            lblCategoria.UseWaitCursor = true;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStock.Location = new Point(60, 294);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(61, 25);
            lblStock.TabIndex = 2;
            lblStock.Text = "Stock:";
            lblStock.UseWaitCursor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(60, 229);
            label3.Name = "label3";
            label3.Size = new Size(68, 25);
            label3.TabIndex = 3;
            label3.Text = "Precio:";
            label3.UseWaitCursor = true;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(60, 165);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(118, 25);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Descripción: ";
            lblDescripcion.UseWaitCursor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(60, 108);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(85, 25);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre:";
            lblNombre.UseWaitCursor = true;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(223, 48);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(249, 27);
            txtCodigo.TabIndex = 6;
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(223, 351);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(249, 27);
            txtCategoria.TabIndex = 7;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(223, 295);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(249, 27);
            txtStock.TabIndex = 8;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(223, 230);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(249, 27);
            txtPrecio.TabIndex = 9;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(223, 166);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(249, 27);
            txtDescripcion.TabIndex = 10;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(223, 109);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(249, 27);
            txtNombre.TabIndex = 11;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(34, 426);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(107, 37);
            btnAceptar.TabIndex = 12;
            btnAceptar.Text = "ACEPTAR";
            btnAceptar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(169, 426);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 37);
            btnModificar.TabIndex = 13;
            btnModificar.Text = "MODIFICAR";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(312, 426);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(97, 37);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(443, 426);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(116, 44);
            btnBuscar.TabIndex = 15;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(571, 490);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAceptar);
            Controls.Add(txtNombre);
            Controls.Add(txtDescripcion);
            Controls.Add(txtPrecio);
            Controls.Add(txtStock);
            Controls.Add(txtCategoria);
            Controls.Add(txtCodigo);
            Controls.Add(lblNombre);
            Controls.Add(lblDescripcion);
            Controls.Add(label3);
            Controls.Add(lblStock);
            Controls.Add(lblCategoria);
            Controls.Add(lblCodigo);
            Name = "Form1";
            Text = "Gestión de Inventario";
            UseWaitCursor = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Label lblCategoria;
        private Label lblStock;
        private Label label3;
        private Label lblDescripcion;
        private Label lblNombre;
        private TextBox txtCodigo;
        private TextBox txtCategoria;
        private TextBox txtStock;
        private TextBox txtPrecio;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Button btnAceptar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnBuscar;
    }
}
