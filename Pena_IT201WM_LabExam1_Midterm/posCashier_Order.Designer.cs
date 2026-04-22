namespace Pena_IT201WM_LabExam1_Midterm
{
    partial class posCashier_Order
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblFoodOrdering = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.FoodBRdbtn = new System.Windows.Forms.RadioButton();
            this.FoodARdbtn = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblOrderImg = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.A_SpecialPizzaCheckbox = new System.Windows.Forms.CheckBox();
            this.A_sideDishCheckbox = new System.Windows.Forms.CheckBox();
            this.A_CokeCheckBox = new System.Windows.Forms.CheckBox();
            this.A_FriescheckBox = new System.Windows.Forms.CheckBox();
            this.A_FriedChickencheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.B_HawaiiancheckBox = new System.Windows.Forms.CheckBox();
            this.B_Friescheckbox = new System.Windows.Forms.CheckBox();
            this.B_carbonaracheckBox = new System.Windows.Forms.CheckBox();
            this.B_Chickencheckbox = new System.Windows.Forms.CheckBox();
            this.B_halohalocheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFoodOrdering
            // 
            this.lblFoodOrdering.AutoSize = true;
            this.lblFoodOrdering.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFoodOrdering.Location = new System.Drawing.Point(138, 9);
            this.lblFoodOrdering.Name = "lblFoodOrdering";
            this.lblFoodOrdering.Size = new System.Drawing.Size(513, 38);
            this.lblFoodOrdering.TabIndex = 0;
            this.lblFoodOrdering.Text = "4JEE Food Ordering Application";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.FoodBRdbtn);
            this.groupBox1.Controls.Add(this.FoodARdbtn);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(17, 71);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(362, 100);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Food Order Choices";
            // 
            // FoodBRdbtn
            // 
            this.FoodBRdbtn.AutoSize = true;
            this.FoodBRdbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FoodBRdbtn.Location = new System.Drawing.Point(59, 62);
            this.FoodBRdbtn.Name = "FoodBRdbtn";
            this.FoodBRdbtn.Size = new System.Drawing.Size(141, 24);
            this.FoodBRdbtn.TabIndex = 2;
            this.FoodBRdbtn.TabStop = true;
            this.FoodBRdbtn.Text = "Food Bundle B";
            this.FoodBRdbtn.UseVisualStyleBackColor = true;
            this.FoodBRdbtn.CheckedChanged += new System.EventHandler(this.FoodBRdbtn_CheckedChanged_1);
            // 
            // FoodARdbtn
            // 
            this.FoodARdbtn.AutoSize = true;
            this.FoodARdbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FoodARdbtn.Location = new System.Drawing.Point(59, 32);
            this.FoodARdbtn.Name = "FoodARdbtn";
            this.FoodARdbtn.Size = new System.Drawing.Size(140, 24);
            this.FoodARdbtn.TabIndex = 1;
            this.FoodARdbtn.TabStop = true;
            this.FoodARdbtn.Text = "Food Bundle A";
            this.FoodARdbtn.UseVisualStyleBackColor = true;
            this.FoodARdbtn.CheckedChanged += new System.EventHandler(this.FoodARdbtn_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblOrderImg);
            this.groupBox2.Controls.Add(this.btnExit);
            this.groupBox2.Controls.Add(this.btnClear);
            this.groupBox2.Controls.Add(this.pictureBox1);
            this.groupBox2.Controls.Add(this.txtDiscount);
            this.groupBox2.Controls.Add(this.lblDiscount);
            this.groupBox2.Controls.Add(this.txtPrice);
            this.groupBox2.Controls.Add(this.lblPrice);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(17, 180);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(362, 389);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Order Details";
            // 
            // lblOrderImg
            // 
            this.lblOrderImg.AutoSize = true;
            this.lblOrderImg.Location = new System.Drawing.Point(11, 209);
            this.lblOrderImg.Name = "lblOrderImg";
            this.lblOrderImg.Size = new System.Drawing.Size(107, 20);
            this.lblOrderImg.TabIndex = 7;
            this.lblOrderImg.Text = "Order Image:";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(189, 334);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(96, 43);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(77, 334);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(96, 43);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Location = new System.Drawing.Point(128, 109);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(210, 210);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(128, 67);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(210, 27);
            this.txtDiscount.TabIndex = 3;
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Location = new System.Drawing.Point(27, 70);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(81, 20);
            this.lblDiscount.TabIndex = 2;
            this.lblDiscount.Text = "Discount:";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(128, 34);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(210, 27);
            this.txtPrice.TabIndex = 1;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(27, 37);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(53, 20);
            this.lblPrice.TabIndex = 0;
            this.lblPrice.Text = "Price:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.A_SpecialPizzaCheckbox);
            this.groupBox3.Controls.Add(this.A_sideDishCheckbox);
            this.groupBox3.Controls.Add(this.A_CokeCheckBox);
            this.groupBox3.Controls.Add(this.A_FriescheckBox);
            this.groupBox3.Controls.Add(this.A_FriedChickencheckBox);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(413, 71);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(362, 241);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Food Bundles A";
            // 
            // A_SpecialPizzaCheckbox
            // 
            this.A_SpecialPizzaCheckbox.AutoSize = true;
            this.A_SpecialPizzaCheckbox.Location = new System.Drawing.Point(34, 202);
            this.A_SpecialPizzaCheckbox.Name = "A_SpecialPizzaCheckbox";
            this.A_SpecialPizzaCheckbox.Size = new System.Drawing.Size(200, 24);
            this.A_SpecialPizzaCheckbox.TabIndex = 4;
            this.A_SpecialPizzaCheckbox.Text = "Special Pizza Delights";
            this.A_SpecialPizzaCheckbox.UseVisualStyleBackColor = true;
            // 
            // A_sideDishCheckbox
            // 
            this.A_sideDishCheckbox.AutoSize = true;
            this.A_sideDishCheckbox.Location = new System.Drawing.Point(34, 160);
            this.A_sideDishCheckbox.Name = "A_sideDishCheckbox";
            this.A_sideDishCheckbox.Size = new System.Drawing.Size(136, 24);
            this.A_sideDishCheckbox.TabIndex = 3;
            this.A_sideDishCheckbox.Text = "4 Side Dishes";
            this.A_sideDishCheckbox.UseVisualStyleBackColor = true;
            // 
            // A_CokeCheckBox
            // 
            this.A_CokeCheckBox.AutoSize = true;
            this.A_CokeCheckBox.Location = new System.Drawing.Point(34, 118);
            this.A_CokeCheckBox.Name = "A_CokeCheckBox";
            this.A_CokeCheckBox.Size = new System.Drawing.Size(96, 24);
            this.A_CokeCheckBox.TabIndex = 2;
            this.A_CokeCheckBox.Text = "1.5 Coke";
            this.A_CokeCheckBox.UseVisualStyleBackColor = true;
            // 
            // A_FriescheckBox
            // 
            this.A_FriescheckBox.AutoSize = true;
            this.A_FriescheckBox.Location = new System.Drawing.Point(34, 74);
            this.A_FriescheckBox.Name = "A_FriescheckBox";
            this.A_FriescheckBox.Size = new System.Drawing.Size(131, 24);
            this.A_FriescheckBox.TabIndex = 1;
            this.A_FriescheckBox.Text = "2 Large Fries";
            this.A_FriescheckBox.UseVisualStyleBackColor = true;
            // 
            // A_FriedChickencheckBox
            // 
            this.A_FriedChickencheckBox.AutoSize = true;
            this.A_FriedChickencheckBox.Location = new System.Drawing.Point(34, 32);
            this.A_FriedChickencheckBox.Name = "A_FriedChickencheckBox";
            this.A_FriedChickencheckBox.Size = new System.Drawing.Size(268, 24);
            this.A_FriedChickencheckBox.TabIndex = 0;
            this.A_FriedChickencheckBox.Text = "10 pcs. Delicious Fried Chicken";
            this.A_FriedChickencheckBox.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.B_HawaiiancheckBox);
            this.groupBox4.Controls.Add(this.B_Friescheckbox);
            this.groupBox4.Controls.Add(this.B_carbonaracheckBox);
            this.groupBox4.Controls.Add(this.B_Chickencheckbox);
            this.groupBox4.Controls.Add(this.B_halohalocheckBox);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(413, 335);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(362, 234);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Food Bundles B";
            // 
            // B_HawaiiancheckBox
            // 
            this.B_HawaiiancheckBox.AutoSize = true;
            this.B_HawaiiancheckBox.Location = new System.Drawing.Point(34, 198);
            this.B_HawaiiancheckBox.Name = "B_HawaiiancheckBox";
            this.B_HawaiiancheckBox.Size = new System.Drawing.Size(225, 24);
            this.B_HawaiiancheckBox.TabIndex = 5;
            this.B_HawaiiancheckBox.Text = "1 Medium Hawaiian Pizza";
            this.B_HawaiiancheckBox.UseVisualStyleBackColor = true;
            // 
            // B_Friescheckbox
            // 
            this.B_Friescheckbox.AutoSize = true;
            this.B_Friescheckbox.Location = new System.Drawing.Point(34, 157);
            this.B_Friescheckbox.Name = "B_Friescheckbox";
            this.B_Friescheckbox.Size = new System.Drawing.Size(179, 24);
            this.B_Friescheckbox.TabIndex = 7;
            this.B_Friescheckbox.Text = "1 Family Pack Fries";
            this.B_Friescheckbox.UseVisualStyleBackColor = true;
            // 
            // B_carbonaracheckBox
            // 
            this.B_carbonaracheckBox.AutoSize = true;
            this.B_carbonaracheckBox.Location = new System.Drawing.Point(34, 115);
            this.B_carbonaracheckBox.Name = "B_carbonaracheckBox";
            this.B_carbonaracheckBox.Size = new System.Drawing.Size(219, 24);
            this.B_carbonaracheckBox.TabIndex = 6;
            this.B_carbonaracheckBox.Text = "1 Family Pack Carbonara";
            this.B_carbonaracheckBox.UseVisualStyleBackColor = true;
            // 
            // B_Chickencheckbox
            // 
            this.B_Chickencheckbox.AutoSize = true;
            this.B_Chickencheckbox.Location = new System.Drawing.Point(34, 71);
            this.B_Chickencheckbox.Name = "B_Chickencheckbox";
            this.B_Chickencheckbox.Size = new System.Drawing.Size(259, 24);
            this.B_Chickencheckbox.TabIndex = 5;
            this.B_Chickencheckbox.Text = "6 pcs. Delicious Fried Chicken";
            this.B_Chickencheckbox.UseVisualStyleBackColor = true;
            // 
            // B_halohalocheckBox
            // 
            this.B_halohalocheckBox.AutoSize = true;
            this.B_halohalocheckBox.Location = new System.Drawing.Point(34, 29);
            this.B_halohalocheckBox.Name = "B_halohalocheckBox";
            this.B_halohalocheckBox.Size = new System.Drawing.Size(284, 24);
            this.B_halohalocheckBox.TabIndex = 4;
            this.B_halohalocheckBox.Text = "4 cups Special Halo Halo Regular";
            this.B_halohalocheckBox.UseVisualStyleBackColor = true;
            // 
            // posCashier_Order
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 581);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblFoodOrdering);
            this.Name = "posCashier_Order";
            this.Text = "posCashier_Order";
            this.Load += new System.EventHandler(this.posCashier_Order_Load);
            this.Shown += new System.EventHandler(this.posCashier_Order_Shown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFoodOrdering;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton FoodARdbtn;
        private System.Windows.Forms.CheckBox A_FriedChickencheckBox;
        private System.Windows.Forms.CheckBox A_sideDishCheckbox;
        private System.Windows.Forms.CheckBox A_CokeCheckBox;
        private System.Windows.Forms.CheckBox A_FriescheckBox;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.CheckBox A_SpecialPizzaCheckbox;
        private System.Windows.Forms.CheckBox B_HawaiiancheckBox;
        private System.Windows.Forms.CheckBox B_Friescheckbox;
        private System.Windows.Forms.CheckBox B_carbonaracheckBox;
        private System.Windows.Forms.CheckBox B_Chickencheckbox;
        private System.Windows.Forms.CheckBox B_halohalocheckBox;
        private System.Windows.Forms.Label lblOrderImg;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.RadioButton FoodBRdbtn;
    }
}