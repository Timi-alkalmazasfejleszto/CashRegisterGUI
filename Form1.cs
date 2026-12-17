namespace CashRegisterGUI
{
    public partial class FrmCashRegister : Form
    {
        public FrmCashRegister()
        {
            InitializeComponent();
            btnExit.Click += BtnExit_Click;
            btnAdd.Click += BtnAdd_Click;
            btnPay.Click += BtnPay_Click;
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPaid.Text, out int paid))
            {
                MessageBox.Show("Ez nem egy egész szám!", "Hiba!" ,MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else 
            {
                reamining = paid - totalprice;
                change = totalprice - paid;
                if(paid < totalprice) 
                {
                    lblChange.Text = "Még hiányzik " + reamining + "Ft";
                }
                else 
                {
                    lblChange.Text = "Visszajáró: " + change +"Ft";
                }
            };
            if (lbxProducts.Items.Count == 0)
            {
                btnPay.Text = "Nincs mit kifizetni";
            };
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string row = $"{txtName.Text} - {nudPrice.Value}";

            if (txtName.Text.Length == 0) 
            {
                MessageBox.Show("Nem addtad meg a termék nevét!", "Hiba!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else 
            { 
                lbxProducts.Items.Add(row);
                txtName.Text = string.Empty;
                nudPrice.Value = 0;
            }
            lblCount.Text = "Tételek száma: " + lbxProducts.Items.Count;
            for (int i = 0; i < lbxProducts.Items.Count; i++)
            {
                totalprice += (int)nudPrice.Value;
            }
            lblTotal.Text = "Összesen: " + totalprice + "Ft";
            if(totalprice == 10000)
            { 
                lblTotal.ForeColor = Color.Green;
            }
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        public int totalprice;

        public int change;

        public int reamining;
    }
}
