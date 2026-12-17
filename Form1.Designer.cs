namespace CashRegisterGUI
{
    partial class FrmCashRegister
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
            txtName = new TextBox();
            nudPrice = new NumericUpDown();
            label2 = new Label();
            btnAdd = new Button();
            lbxProducts = new ListBox();
            lblCount = new Label();
            lblTotal = new Label();
            label3 = new Label();
            txtPaid = new TextBox();
            btnPay = new Button();
            lblChange = new Label();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(79, 23);
            label1.TabIndex = 0;
            label1.Text = "Termék neve:";
            // 
            // txtName
            // 
            txtName.Location = new Point(97, 6);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "termék neve";
            txtName.Size = new Size(182, 23);
            txtName.TabIndex = 1;
            // 
            // nudPrice
            // 
            nudPrice.Location = new Point(97, 35);
            nudPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(182, 23);
            nudPrice.TabIndex = 2;
            nudPrice.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label2
            // 
            label2.Location = new Point(12, 37);
            label2.Name = "label2";
            label2.Size = new Size(79, 23);
            label2.TabIndex = 3;
            label2.Text = "Egységár (Ft):";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(298, 6);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 52);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Hozzáadás";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lbxProducts
            // 
            lbxProducts.FormattingEnabled = true;
            lbxProducts.Location = new Point(23, 76);
            lbxProducts.Name = "lbxProducts";
            lbxProducts.Size = new Size(322, 199);
            lbxProducts.TabIndex = 5;
            // 
            // lblCount
            // 
            lblCount.Location = new Point(23, 289);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(124, 23);
            lblCount.TabIndex = 6;
            lblCount.Text = "Tételek száma: 0";
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(221, 289);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(124, 23);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Összesen: 0 Ft";
            // 
            // label3
            // 
            label3.Location = new Point(23, 323);
            label3.Name = "label3";
            label3.Size = new Size(79, 23);
            label3.TabIndex = 8;
            label3.Text = "Fizetett (Ft):";
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(108, 320);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(113, 23);
            txtPaid.TabIndex = 9;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(245, 315);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(128, 31);
            btnPay.TabIndex = 10;
            btnPay.Text = "Fizetés";
            btnPay.UseVisualStyleBackColor = true;
            // 
            // lblChange
            // 
            lblChange.Location = new Point(23, 359);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(151, 23);
            lblChange.TabIndex = 11;
            lblChange.Text = "Visszajáró: 0 Ft";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(193, 359);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(127, 23);
            btnExit.TabIndex = 12;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // FrmCashRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(388, 402);
            Controls.Add(btnExit);
            Controls.Add(lblChange);
            Controls.Add(btnPay);
            Controls.Add(txtPaid);
            Controls.Add(label3);
            Controls.Add(lblTotal);
            Controls.Add(lblCount);
            Controls.Add(lbxProducts);
            Controls.Add(btnAdd);
            Controls.Add(label2);
            Controls.Add(nudPrice);
            Controls.Add(txtName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmCashRegister";
            Text = "Sarokbolt - pénztár";
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private NumericUpDown nudPrice;
        private Label label2;
        private Button btnAdd;
        private ListBox lbxProducts;
        private Label lblCount;
        private Label lblTotal;
        private Label label3;
        private TextBox txtPaid;
        private Button btnPay;
        private Label lblChange;
        private Button btnExit;
    }
}
