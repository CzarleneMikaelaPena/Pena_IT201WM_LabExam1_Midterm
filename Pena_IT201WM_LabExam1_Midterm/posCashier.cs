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
    public partial class posCashier : Form
    {
        public posCashier()
        {
            InitializeComponent();
            txtItemName.Enabled = false;
            txtPrice.Enabled = false;
            txtDiscount.Enabled = false;
            txtDiscounted.Enabled = false;
            txtTotalQuantity.Enabled = false;
            txtTotalDiscount.Enabled = false;
            txtTotalDiscounted.Enabled = false;
            txtChange.Enabled = false;
        }

        private void posCashier_Load(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void rdbtnSenior_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int qty;
                double price, discount_amt, discounted_amt;

                qty = Convert.ToInt32(txtQuantity.Text);
                price = Convert.ToDouble(txtPrice.Text);

                discount_amt = (qty * price) * 0.30;
                discounted_amt = (qty * price) - discount_amt;

                txtDiscount.Text = discount_amt.ToString("n");
                txtDiscounted.Text = discounted_amt.ToString("n");

                rdbtnDisc.Checked = false;
                rdbtnEmployee.Checked = false;
                rdbtnNoDisc.Checked = false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for quantity and price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show("The value entered is too large.", "Overflow Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rdbtnDisc_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int qty;
                double price, discount_amt, discounted_amt;

                qty = Convert.ToInt32(txtQuantity.Text);
                price = Convert.ToDouble(txtPrice.Text);

                discount_amt = (qty * price) * 0.10;
                discounted_amt = (qty * price) - discount_amt;

                txtDiscount.Text = discount_amt.ToString("n");
                txtDiscounted.Text = discounted_amt.ToString("n");

                rdbtnSenior.Checked = false;
                rdbtnEmployee.Checked = false;
                rdbtnNoDisc.Checked = false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for quantity and price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show("The value entered is too large.", "Overflow Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rdbtnEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int qty;
                double price, discount_amt, discounted_amt;

                qty = Convert.ToInt32(txtQuantity.Text);
                price = Convert.ToDouble(txtPrice.Text);

                discount_amt = (qty * price) * 0.15;
                discounted_amt = (qty * price) - discount_amt;

                txtDiscount.Text = discount_amt.ToString("n");
                txtDiscounted.Text = discounted_amt.ToString("n");

                rdbtnSenior.Checked = false;
                rdbtnDisc.Checked = false;
                rdbtnNoDisc.Checked = false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for quantity and price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show("The value entered is too large.", "Overflow Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rdbtnNoDisc_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int qty;
                double price, discount_amt, discounted_amt;

                qty = Convert.ToInt32(txtQuantity.Text);
                price = Convert.ToDouble(txtPrice.Text);

                discount_amt = (qty * price) * 0;
                discounted_amt = (qty * price) - discount_amt;

                txtDiscount.Text = discount_amt.ToString("n");
                txtDiscounted.Text = discounted_amt.ToString("n");

                rdbtnSenior.Checked = false;
                rdbtnDisc.Checked = false;
                rdbtnEmployee.Checked = false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for quantity and price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show("The value entered is too large.", "Overflow Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int qty;
                int qty_total;
                double discount_amt, discounted_amt, cash_rendered, change;
                double total_discount, total_discounted;

                qty = Convert.ToInt32(txtQuantity.Text);
                discount_amt = Convert.ToDouble(txtDiscount.Text);
                discounted_amt = Convert.ToDouble(txtDiscounted.Text);
                cash_rendered = Convert.ToDouble(txtCash.Text);

                qty_total = string.IsNullOrWhiteSpace(txtTotalQuantity.Text) ? 0 : Convert.ToInt32(txtTotalQuantity.Text);
                total_discount = string.IsNullOrWhiteSpace(txtTotalDiscount.Text) ? 0 : Convert.ToDouble(txtTotalDiscount.Text);
                total_discounted = string.IsNullOrWhiteSpace(txtTotalDiscounted.Text) ? 0 : Convert.ToDouble(txtTotalDiscounted.Text);

                qty_total += qty;
                total_discount += discount_amt;
                total_discounted += discounted_amt;

                change = cash_rendered - total_discounted;

                txtTotalQuantity.Text = qty_total.ToString();
                txtTotalDiscount.Text = total_discount.ToString("n");
                txtTotalDiscounted.Text = total_discounted.ToString("n");
                txtChange.Text = change.ToString("n");
                txtCash.Text = cash_rendered.ToString("n");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show("One of the numbers is too large.", "Overflow Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtItemName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDiscount.Clear();
            txtDiscounted.Clear();
            txtTotalQuantity.Clear();
            txtTotalDiscount.Clear();
            txtTotalDiscounted.Clear();
            rdbtnSenior.Checked = false;
            rdbtnDisc.Checked = false;
            rdbtnEmployee.Checked = false;
            rdbtnNoDisc.Checked = false;
            txtChange.Clear();
            txtCash.Clear();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtItemName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDiscount.Clear();
            txtDiscounted.Clear();
            txtTotalQuantity.Clear();
            txtTotalDiscount.Clear();
            txtTotalDiscounted.Clear();
            rdbtnSenior.Checked = false;
            rdbtnDisc.Checked = false;
            rdbtnEmployee.Checked = false;
            rdbtnNoDisc.Checked = false;
            txtChange.Clear();
            txtCash.Clear();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Combo Meal A";
            txtPrice.Text = "89.50";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Breakfast Meal 1";
            txtPrice.Text = "101.50";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Breakfast Meal 2";
            txtPrice.Text = "100.50";
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Chicken Meal A";
            txtPrice.Text = "111.50";
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Combo Meal B";
            txtPrice.Text = "120.50";
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Group Meal A";
            txtPrice.Text = "90.50";
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Group Meal B";
            txtPrice.Text = "101.50";
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "ChickSpag Meal A";
            txtPrice.Text = "123.50";
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Twin Fries";
            txtPrice.Text = "188.00";
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Family Meal A";
            txtPrice.Text = "680.50";
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Spag Meal A";
            txtPrice.Text = "199.50";
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Jolly Shake";
            txtPrice.Text = "99.00";
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "KFC Burger Meal 1";
            txtPrice.Text = "190.50";
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Chick Group Meal";
            txtPrice.Text = "121.50";
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "KFC Family Meal A";
            txtPrice.Text = "599.50";
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "KFC Chicken Meal";
            txtPrice.Text = "91.50";
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "KFC ChowFun";
            txtPrice.Text = "81.50";
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Burger and Chicken";
            txtPrice.Text = "71.50";
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "KFC Combo Meal";
            txtPrice.Text = "211.50";
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "KFC Family Meal B";
            txtPrice.Text = "576.00";
        }
    }
}
