using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Pizza_Project
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
           
        }

        float GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
            else if (rbMedium.Checked)
            {
                return Convert.ToSingle(rbMedium.Tag);
            }
            else
            {
                return Convert.ToSingle(rbLarge.Tag);
            }
        }

        float CalculateToppingsPrice()
        {
            float ToppingsPrice = 0;

            if (chbExtraCheese.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chbExtraCheese.Tag);
            }

            if (chbMushrooms.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chbMushrooms.Tag);
            }

            if (chbTomatoes.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chbTomatoes.Tag);
            }

            if (chbOnion.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chbOnion.Tag);
            }

            if (chbOlives.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chbOlives.Tag);
            }

            if (chbGreenPeppers.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chbGreenPeppers.Tag);
            }

            return ToppingsPrice;
        }

        float GetSelectedCrustPrice()
        {
            if (rbThinCrust.Checked)
            {
                return Convert.ToSingle(rbThinCrust.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThickCrust.Tag);
            }
        }

        float CalculateTotalPrice()
        {
            return GetSelectedSizePrice() + CalculateToppingsPrice() + GetSelectedCrustPrice();
        }

        void UpdateTotalPrice()
        {
            lblPrice.Text = CalculateTotalPrice().ToString() + ".-";
        }

        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rbMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }

            if (rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rbThinCrust.Checked)
            {
                lblCrustType.Text = "Thin Crust";
            }
            
            if (rbThickCrust.Checked)
            {
                lblCrustType.Text = "Thick Crust";
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";

            if (chbExtraCheese.Checked)
            {
                sToppings = "Extra Cheese";
            }

            if (chbMushrooms.Checked)
            {
                sToppings += ", Mushrooms";
            }

            if (chbTomatoes.Checked)
            {
                sToppings += ", Tomatoes";
            }

            if (chbOnion.Checked)
            {
                sToppings += ", Onion";
            }

            if (chbOlives.Checked)
            {
                sToppings += ", Olives";
            }

            if (chbGreenPeppers.Checked)
            {
                sToppings += ", Green Peppers";
            }

            if (sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1, sToppings.Length - 1).Trim();
            }

            if (sToppings == "")
            {
                sToppings = "No Toppings";
            }

            lblToppings.Text = sToppings;
        }

        void UpdateWhereToEat()
        {
            if (rbEatHere.Checked)
            {
                lblWhereToEat.Text = "Eat Here";
            }
            else if (rbTakeaway.Checked)
            {
                lblWhereToEat.Text = "Takeaway";
            }
            
        }

        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateTotalPrice();
        }

        void ResetForm()
        {
            //Reset Groups
            gbSize.Enabled = true;
            gbCrustType.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;

            //Reset Size
            rbMedium.Checked = true;

            //Reset Crust Type
            rbThinCrust.Checked = true;

            //Reset Toppings
            chbExtraCheese.Checked = false;
            chbMushrooms.Checked = false;
            chbTomatoes.Checked = false;
            chbOnion.Checked = false;
            chbOlives.Checked = false;
            chbGreenPeppers.Checked = false;

            //Reset Where to Eat
            rbEatHere.Checked = true;

            //Reset Order Button
            btnOrderPizza.Enabled = true;

        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Comfirm", MessageBoxButtons.OKCancel,
                                MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnOrderPizza.Enabled = false;
                gbSize.Enabled = false;
                gbCrustType.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
            }
            else
            {
                MessageBox.Show("Update your order", "Update", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chbExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbEatHere_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeaway_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }
    }
}
 
