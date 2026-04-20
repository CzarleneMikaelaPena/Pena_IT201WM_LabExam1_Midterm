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
    public partial class simplePOS : Form
    {
        public simplePOS()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Breakfast Meal B";
            txtPrice.Text = "121.30";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Friend Meal A";
            txtPrice.Text = "391.90";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Double Value Meal A";
            txtPrice.Text = "191.00";
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Family Combo Meal B";
            txtPrice.Text = "799.30";
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Breakfast Meal A";
            txtPrice.Text = "91.30";
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Breakfast Meal A";
            txtPrice.Text = "91.30";
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pasta Meal 101";
            txtPrice.Text = "98.00";
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Family Combo A";
            txtPrice.Text = "999.90";
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Chicken Meal A";
            txtPrice.Text = "177.30";
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Lunch Value Meal 1";
            txtPrice.Text = "199.10";
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Double Palabok Meal";
            txtPrice.Text = "120.50";
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Chicken Meal 2";
            txtPrice.Text = "191.30";
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pancake Value Meal A";
            txtPrice.Text = "97.30";
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Breakfast Meal B";
            txtPrice.Text = "133.30";
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Lunch Value Meal B";
            txtPrice.Text = "191.30";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtItemName.Clear();
            txtPrice.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
