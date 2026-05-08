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
    public partial class PizzaOrder : Form
    {
        public PizzaOrder()
        {
            InitializeComponent();

            TotalPrice();


        }
        double getSizePrice()
        {
            if (rdSizeSmall.Checked)
            {
                return Convert.ToSingle(rdSizeSmall.Tag);
            }
            if (rdSizeMeduim.Checked)
            {
                return Convert.ToSingle(rdSizeMeduim.Tag);
            }
            if (rdSizeLarg.Checked)
            {
                return Convert.ToSingle(rdSizeLarg.Tag);
            }
            return 0;
        }
        double getCrustTypePrice()
        {
            if (rdThinCrust.Checked)
            {
                return Convert.ToSingle(rdThinCrust.Tag);
            }
            if (rdThinkCrust.Checked)
            {
                return Convert.ToSingle(rdThinkCrust.Tag);
            }
            return 0;
        }
        double getToppingsPrins()
        {
            double totalToppingsPrice = 0;
            if (chkChees.Checked)
            {
                totalToppingsPrice += Convert.ToSingle(chkChees.Tag);
            }
            if (chkMushrooms.Checked)
            {
                totalToppingsPrice += Convert.ToSingle(chkMushrooms.Tag);
            }
            if (chkTomatoes.Checked)
            {
                totalToppingsPrice += Convert.ToSingle(chkTomatoes.Tag);
            }
      
            if (chkOlives.Checked)
            {
                totalToppingsPrice += Convert.ToSingle(chkOlives.Tag);
            }
            if (chkOnion.Checked)
            {
                totalToppingsPrice += Convert.ToSingle(chkOnion.Tag);
            }
            if (chkGreenPeppers.Checked)
            {
                totalToppingsPrice += Convert.ToSingle(chkGreenPeppers.Tag);
            }
            return totalToppingsPrice;
        }
        double getTotalPrice()
        {
            int PizaCount = Convert.ToInt32(numericUpDown1.Value);
            return PizaCount*( getSizePrice() + getCrustTypePrice() + getToppingsPrins());
        }
        private void TotalPrice()
        {
            
            lbPrice.Text = "$" + getTotalPrice().ToString();

        }
        private void UpdateSize()
        {
            TotalPrice();
            if (rdSizeSmall.Checked)
            {
                lbSizeValue.Text = "Small";
                return;
            }
            if (rdSizeMeduim.Checked)
            {
                lbSizeValue.Text = "Meduim";
                return;
            }
            if (rdSizeLarg.Checked)
            {
                lbSizeValue.Text = "Larg";
                return;
            }

        }
        void UpdateCrust()
        {
            TotalPrice();
            if (rdThinCrust.Checked)
            {
                lbCrustTypeValue.Text = "Thin Crust";
            }
            if (rdThinkCrust.Checked)
            {
                lbCrustTypeValue.Text = "Think Crust";

            }
        }
        void UpdateWhereToEat()
        {
            if (rdEatIn.Checked)
            {
                lbWhereToEatValue.Text = "Eat In";
            }
            if (rdTakeOut.Checked)
            {
                lbWhereToEatValue.Text = "Take Out";
            }
        }
        void UpdateToppings()
        {
            TotalPrice();
            string Toppings = "";
            if (chkChees.Checked)
            {
                Toppings += "Extra Chess, ";
            }
            if (chkMushrooms.Checked)
            {
                Toppings += "Mushrooms, ";

            }
            if (chkTomatoes.Checked)
            {
                Toppings += "Tomatoes, ";

            }
            if (chkOlives.Checked)
            {
                Toppings += "Olives, ";

            }
            if (chkOnion.Checked)
            {
                Toppings += "Onion, ";
            }
            if (chkGreenPeppers.Checked)
            {
                Toppings += "Green Peppers, ";
            }

            if (Toppings == "")
            {
                Toppings = "No Toppings, ";
            }
            Toppings = Toppings.Substring(0, Toppings.Length - 2)+'.'; 
            lbToppingsValue.Text = Toppings;
        }
        private void rdSizeSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdSizeMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();

        }

        private void rdSizeLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();

        }

        private void rdThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();

        }

        private void rdTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();

        }

        private void chkChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();


        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {

            UpdateToppings();


        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {

            UpdateToppings();


        }


        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
          if(  MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if(MessageBox.Show("Order Placed Successfuly :-)", "Success") == DialogResult.OK)
                {
                    gbSize.Enabled = false;
                    gbCrustType.Enabled = false;
                    gbTopping.Enabled = false;
                    gbWhereToEat.Enabled = false;
                    btnOrderPizza.Enabled = false;
                    btnResetForm.Focus();
                }
               
            }
        }
        void LoadDefaultForm()
        {
            rdSizeSmall.Checked = true;
            rdThinCrust.Checked = true;
            rdEatIn.Checked = true;
            chkTomatoes.Checked = false;
            chkChees.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkGreenPeppers.Checked = false;
            UpdateToppings();
            TotalPrice();
        }
        private void btnResetForm_Click(object sender, EventArgs e)
        {
            LoadDefaultForm();
            gbSize.Enabled = true;
            gbCrustType.Enabled = true ;
            gbTopping.Enabled = true ;
            gbWhereToEat.Enabled = true;
            btnOrderPizza.Enabled = true;
            
        }

        private void PizzaOrder_Load(object sender, EventArgs e)
        {
            LoadDefaultForm();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            TotalPrice();
        }
    }
}
