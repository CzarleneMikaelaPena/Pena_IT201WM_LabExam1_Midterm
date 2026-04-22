using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pena_IT201WM_LabExam1_Midterm
{
    public partial class posCashier_Order : Form
    {
        public posCashier_Order()
        {
            InitializeComponent();
        }

        private void posCashier_Order_Load(object sender, EventArgs e)
        {

        }

        private void FoodARdbtn_CheckedChanged(object sender, EventArgs e)
        {

            FoodBRdbtn.Checked = false;

            A_CokeCheckBox.Checked = true;
            A_FriedChickencheckBox.Checked = true;
            A_FriescheckBox.Checked = true;
            A_sideDishCheckbox.Checked = true;
            A_SpecialPizzaCheckbox.Checked = true;

            B_carbonaracheckBox.Checked = false;
            B_Chickencheckbox.Checked = false;
            B_Friescheckbox.Checked = false;
            B_halohalocheckBox.Checked = false;
            B_HawaiiancheckBox.Checked = false;

            txtPrice.Text = "P1,000.00";
            txtDiscount.Text = "(20% of the Price) P200.00";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            FoodARdbtn.Checked = false;
            FoodBRdbtn.Checked = false;

            A_CokeCheckBox.Checked = false;
            A_FriedChickencheckBox.Checked = false;
            A_FriescheckBox.Checked = false;
            A_sideDishCheckbox.Checked = false;
            A_SpecialPizzaCheckbox.Checked = false;

            B_carbonaracheckBox.Checked = false;
            B_Chickencheckbox.Checked = false;
            B_Friescheckbox.Checked = false;
            B_halohalocheckBox.Checked = false;
            B_HawaiiancheckBox.Checked = false;

            txtPrice.Clear();
            txtDiscount.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FoodBRdbtn_CheckedChanged_1(object sender, EventArgs e)
        {

            FoodARdbtn.Checked = false;

            A_CokeCheckBox.Checked = false;
            A_FriedChickencheckBox.Checked = false;
            A_FriescheckBox.Checked = false;
            A_sideDishCheckbox.Checked = false;
            A_SpecialPizzaCheckbox.Checked = false;

            B_carbonaracheckBox.Checked = true;
            B_Chickencheckbox.Checked = true;
            B_Friescheckbox.Checked = true;
            B_halohalocheckBox.Checked = true;
            B_HawaiiancheckBox.Checked = true;

            txtPrice.Text = "P1,299.00";
            txtDiscount.Text = "(15% of the Price) P194.85";
        }

        private void posCashier_Order_Shown(object sender, EventArgs e)
        {

            FoodARdbtn.Checked = false;
            FoodBRdbtn.Checked = false;

            FoodARdbtn.Checked = false;
            FoodBRdbtn.Checked = false;

            A_CokeCheckBox.Checked = false;
            A_FriedChickencheckBox.Checked = false;
            A_FriescheckBox.Checked = false;
            A_sideDishCheckbox.Checked = false;
            A_SpecialPizzaCheckbox.Checked = false;

            B_carbonaracheckBox.Checked = false;
            B_Chickencheckbox.Checked = false;
            B_Friescheckbox.Checked = false;
            B_halohalocheckBox.Checked = false;
            B_HawaiiancheckBox.Checked = false;

            txtPrice.Clear();
            txtDiscount.Clear();
        }
    }
}
