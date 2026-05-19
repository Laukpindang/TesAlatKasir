namespace TesAlat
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
            txtBarcode = new TextBox();
            listCart = new ListBox();
            labelBarang = new Label();
            lblTotal = new Label();
            btnPrint = new Button();
            SuspendLayout();
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(41, 55);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(242, 31);
            txtBarcode.TabIndex = 0;
            // 
            // listCart
            // 
            listCart.FormattingEnabled = true;
            listCart.Location = new Point(41, 112);
            listCart.Name = "listCart";
            listCart.Size = new Size(242, 229);
            listCart.TabIndex = 1;
            // 
            // labelBarang
            // 
            labelBarang.AutoSize = true;
            labelBarang.Location = new Point(41, 27);
            labelBarang.Name = "labelBarang";
            labelBarang.Size = new Size(114, 25);
            labelBarang.TabIndex = 2;
            labelBarang.Text = "Kode barang";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(346, 112);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(108, 25);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total harga: ";
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(346, 307);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(112, 34);
            btnPrint.TabIndex = 4;
            btnPrint.Text = "Cetak struk";
            btnPrint.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPrint);
            Controls.Add(lblTotal);
            Controls.Add(labelBarang);
            Controls.Add(listCart);
            Controls.Add(txtBarcode);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBarcode;
        private ListBox listCart;
        private Label labelBarang;
        private Label lblTotal;
        private Button btnPrint;
    }
}
