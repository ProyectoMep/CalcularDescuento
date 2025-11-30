namespace CalcularDescuento
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.NameProduct = new System.Windows.Forms.Label();
            this.Nombre = new System.Windows.Forms.TextBox();
            this.Price = new System.Windows.Forms.Label();
            this.Precio = new System.Windows.Forms.TextBox();
            this.Tipo = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.CalcularButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NameProduct
            // 
            this.NameProduct.AutoSize = true;
            this.NameProduct.Location = new System.Drawing.Point(319, 55);
            this.NameProduct.Name = "NameProduct";
            this.NameProduct.Size = new System.Drawing.Size(153, 13);
            this.NameProduct.TabIndex = 0;
            this.NameProduct.Text = "Indique el nombre del producto";
            this.NameProduct.Click += new System.EventHandler(this.NameProduct_Click);
            // 
            // Nombre
            // 
            this.Nombre.Location = new System.Drawing.Point(322, 71);
            this.Nombre.Name = "Nombre";
            this.Nombre.Size = new System.Drawing.Size(150, 20);
            this.Nombre.TabIndex = 1;
            this.Nombre.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Price
            // 
            this.Price.AutoSize = true;
            this.Price.Location = new System.Drawing.Point(351, 117);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(85, 13);
            this.Price.TabIndex = 2;
            this.Price.Text = "Indique el precio";
            this.Price.Click += new System.EventHandler(this.Price_Click);
            // 
            // Precio
            // 
            this.Precio.Location = new System.Drawing.Point(316, 133);
            this.Precio.Name = "Precio";
            this.Precio.Size = new System.Drawing.Size(150, 20);
            this.Precio.TabIndex = 3;
            // 
            // Tipo
            // 
            this.Tipo.FormattingEnabled = true;
            this.Tipo.Items.AddRange(new object[] {
            "Tecnología",
            "Alimento"});
            this.Tipo.Location = new System.Drawing.Point(316, 203);
            this.Tipo.Name = "Tipo";
            this.Tipo.Size = new System.Drawing.Size(150, 21);
            this.Tipo.TabIndex = 4;
            this.Tipo.SelectedIndexChanged += new System.EventHandler(this.TipoProducto_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(319, 187);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Seleccione el tipo de producto";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // CalcularButton
            // 
            this.CalcularButton.Location = new System.Drawing.Point(354, 230);
            this.CalcularButton.Name = "CalcularButton";
            this.CalcularButton.Size = new System.Drawing.Size(75, 23);
            this.CalcularButton.TabIndex = 6;
            this.CalcularButton.Text = "Calcular descuento";
            this.CalcularButton.UseVisualStyleBackColor = true;
            this.CalcularButton.Click += new System.EventHandler(this.ResultadoButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.CalcularButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Tipo);
            this.Controls.Add(this.Precio);
            this.Controls.Add(this.Price);
            this.Controls.Add(this.Nombre);
            this.Controls.Add(this.NameProduct);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label NameProduct;
        private System.Windows.Forms.TextBox Nombre;
        private System.Windows.Forms.Label Price;
        private System.Windows.Forms.TextBox Precio;
        private System.Windows.Forms.ComboBox Tipo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CalcularButton;
    }
}

