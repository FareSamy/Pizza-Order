namespace Pizza_Order
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }
            if (rbMeduim.Checked)
            {
                lblSize.Text = "Meduim";
                return;
            }
            if (rbLarg.Checked)
            {
                lblSize.Text = "Larg";
                return;
            }
        }

        float GetSlectedSize()
        {
            if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);
            else if (rbMeduim.Checked)
                return Convert.ToSingle(rbMeduim.Tag);
            else
                return Convert.ToSingle(rbLarg.Tag);

        }

        float CalculatToppingPrice()
        {
            float ToppingPrice = 0;

            if (cbExtraChees.Checked)
            {
                ToppingPrice += Convert.ToSingle(cbExtraChees.Tag);
            }
            if (cbOnion.Checked)
            {
                ToppingPrice += Convert.ToSingle(cbOnion.Tag);

            }
            if (cbGreenPaper.Checked)
            {
                ToppingPrice += Convert.ToSingle(cbGreenPaper.Tag);

            }
            if (cbOlives.Checked)
            {
                ToppingPrice += Convert.ToSingle(cbOlives.Tag);

            }
            if (cbMushroom.Checked)
            {
                ToppingPrice += Convert.ToSingle(cbMushroom.Tag);

            }
            if (cbTomatom.Checked)
            {
                ToppingPrice += Convert.ToSingle(cbTomatom.Tag);

            }
            return ToppingPrice;
        }

        float GetSlectedCrustPrice()
        {

            if (rbThin.Checked)
            {
                return Convert.ToSingle(rbThin.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThink.Tag);
            }


        }

        float CalculatTotalPrice()
        {
            return GetSlectedSize() + GetSlectedCrustPrice() + CalculatToppingPrice();
        }

        void UpdateTotalPrice()
        {

            lblTotalPrice.Text = "$" + CalculatTotalPrice().ToString();
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rbThink.Checked)
            {
                lblCrustType.Text = "Think Crust";

            }
            if (rbThin.Checked)
            {
                lblCrustType.Text = " Thin Crust";
            }

        }

        void ResetForm()
        {

            btnOrderPizza.Enabled = true;
            gbSize.Enabled = true;
            gbTopping.Enabled = true;
            gbWhereToEat.Enabled = true;
            gbCrustType.Enabled = true;
            rbMeduim.Checked = true;

            cbExtraChees.Checked = false;
            cbGreenPaper.Checked = false;
            cbMushroom.Checked = false;
            cbOlives.Checked = false;
            cbTomatom.Checked = false;
            cbOnion.Checked = false;

            rbEatIn.Checked = true;
            rbThin.Checked = true;
        }
        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sTopping = "";
            if (cbExtraChees.Checked)
            {
                sTopping = "Extra Chees";
            }
            if (cbGreenPaper.Checked)
            {
                sTopping += ", Green Paper";
            }
            if (cbMushroom.Checked)
            {
                sTopping += ", Mashroom";
            }
            if (cbOlives.Checked)
            {
                sTopping += ", Olives";
            }
            if (cbOnion.Checked)
            {
                sTopping += ", Onion";
            }
            if (cbTomatom.Checked)
            {
                sTopping += ", Tomatom";
            }

            if (sTopping.StartsWith(","))
            {

                sTopping = sTopping.Substring(1, sTopping.Length - 1).Trim();
            }

            if (sTopping == "")
                sTopping = "No Toppings";

            lblToppings.Text = sTopping;

        }

        void UpdateWhereToEat()
        {

            if (rbEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In";
            }
            else
            {
                lblWhereToEat.Text = "Take Out";
            }
        }
        void UpdaateOrderSymmary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateTotalPrice();
            UpdateWhereToEat();

        }
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnOrderPizza.Enabled = false;
                gbSize.Enabled = false;
                gbTopping.Enabled = false;
                gbWhereToEat.Enabled = false;
                gbCrustType.Enabled = false;
            }

        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void gbTopping_Enter(object sender, EventArgs e)
        {

        }

        private void cbExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbMushroom_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void cbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void cbTomatom_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void cbGreenPaper_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();

        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void gbCrustType_Enter(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void lblTotalPrice_Click(object sender, EventArgs e)
        {

        }

        private void gbSize_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdaateOrderSymmary();
        }

        private void lblWhereToEat_Click(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }
    }
}
