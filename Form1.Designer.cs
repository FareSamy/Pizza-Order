namespace Pizza_Order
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
            label1 = new Label();
            gbSize = new GroupBox();
            rbMeduim = new RadioButton();
            rbSmall = new RadioButton();
            rbLarg = new RadioButton();
            gbCrustType = new GroupBox();
            rbThink = new RadioButton();
            rbThin = new RadioButton();
            cbMushroom = new CheckBox();
            gbTopping = new GroupBox();
            cbOnion = new CheckBox();
            cbExtraChees = new CheckBox();
            cbGreenPaper = new CheckBox();
            cbOlives = new CheckBox();
            cbTomatom = new CheckBox();
            gbWhereToEat = new GroupBox();
            rbTakeOut = new RadioButton();
            rbEatIn = new RadioButton();
            btnOrderPizza = new Button();
            btnResetForm = new Button();
            gbSummary = new GroupBox();
            lblWhereToEat = new Label();
            lblCrustType = new Label();
            lblToppings = new Label();
            lblSize = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblTotalPrice = new Label();
            gbSize.SuspendLayout();
            gbCrustType.SuspendLayout();
            gbTopping.SuspendLayout();
            gbWhereToEat.SuspendLayout();
            gbSummary.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Protest Revolution", 65F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(148, -25);
            label1.Name = "label1";
            label1.Size = new Size(662, 135);
            label1.TabIndex = 1;
            label1.Text = "Make Your Pizza";
            // 
            // gbSize
            // 
            gbSize.Controls.Add(rbMeduim);
            gbSize.Controls.Add(rbSmall);
            gbSize.Controls.Add(rbLarg);
            gbSize.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbSize.ForeColor = Color.Black;
            gbSize.Location = new Point(12, 139);
            gbSize.Name = "gbSize";
            gbSize.Size = new Size(135, 206);
            gbSize.TabIndex = 3;
            gbSize.TabStop = false;
            gbSize.Text = "Size";
            gbSize.Enter += gbSize_Enter;
            // 
            // rbMeduim
            // 
            rbMeduim.AutoSize = true;
            rbMeduim.Checked = true;
            rbMeduim.Location = new Point(40, 113);
            rbMeduim.Name = "rbMeduim";
            rbMeduim.Size = new Size(95, 26);
            rbMeduim.TabIndex = 6;
            rbMeduim.TabStop = true;
            rbMeduim.Tag = "30";
            rbMeduim.Text = "Meduim";
            rbMeduim.UseVisualStyleBackColor = true;
            rbMeduim.CheckedChanged += rbMeduim_CheckedChanged;
            // 
            // rbSmall
            // 
            rbSmall.AutoSize = true;
            rbSmall.Location = new Point(40, 58);
            rbSmall.Name = "rbSmall";
            rbSmall.Size = new Size(75, 26);
            rbSmall.TabIndex = 4;
            rbSmall.Tag = "20";
            rbSmall.Text = "Small";
            rbSmall.UseVisualStyleBackColor = true;
            rbSmall.CheckedChanged += rbSmall_CheckedChanged;
            // 
            // rbLarg
            // 
            rbLarg.AutoSize = true;
            rbLarg.Location = new Point(40, 163);
            rbLarg.Name = "rbLarg";
            rbLarg.Size = new Size(66, 26);
            rbLarg.TabIndex = 5;
            rbLarg.Tag = "40";
            rbLarg.Text = "Larg";
            rbLarg.UseVisualStyleBackColor = true;
            rbLarg.CheckedChanged += rbLarg_CheckedChanged;
            // 
            // gbCrustType
            // 
            gbCrustType.Controls.Add(rbThink);
            gbCrustType.Controls.Add(rbThin);
            gbCrustType.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbCrustType.Location = new Point(12, 402);
            gbCrustType.Name = "gbCrustType";
            gbCrustType.Size = new Size(135, 138);
            gbCrustType.TabIndex = 4;
            gbCrustType.TabStop = false;
            gbCrustType.Text = "Crust Type";
            gbCrustType.Enter += gbCrustType_Enter;
            // 
            // rbThink
            // 
            rbThink.AutoSize = true;
            rbThink.Location = new Point(40, 107);
            rbThink.Name = "rbThink";
            rbThink.Size = new Size(73, 26);
            rbThink.TabIndex = 6;
            rbThink.Tag = "5";
            rbThink.Text = "Think";
            rbThink.UseVisualStyleBackColor = true;
            // 
            // rbThin
            // 
            rbThin.AutoSize = true;
            rbThin.Checked = true;
            rbThin.Location = new Point(40, 59);
            rbThin.Name = "rbThin";
            rbThin.Size = new Size(64, 26);
            rbThin.TabIndex = 5;
            rbThin.TabStop = true;
            rbThin.Tag = "0";
            rbThin.Text = "Thin";
            rbThin.UseVisualStyleBackColor = true;
            rbThin.CheckedChanged += rbThin_CheckedChanged;
            // 
            // cbMushroom
            // 
            cbMushroom.AutoSize = true;
            cbMushroom.Location = new Point(6, 88);
            cbMushroom.Name = "cbMushroom";
            cbMushroom.Size = new Size(118, 26);
            cbMushroom.TabIndex = 5;
            cbMushroom.Tag = "5";
            cbMushroom.Text = "Mshrooms";
            cbMushroom.UseVisualStyleBackColor = true;
            cbMushroom.CheckedChanged += cbMushroom_CheckedChanged;
            // 
            // gbTopping
            // 
            gbTopping.Controls.Add(cbOnion);
            gbTopping.Controls.Add(cbExtraChees);
            gbTopping.Controls.Add(cbGreenPaper);
            gbTopping.Controls.Add(cbMushroom);
            gbTopping.Controls.Add(cbOlives);
            gbTopping.Controls.Add(cbTomatom);
            gbTopping.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbTopping.Location = new Point(350, 149);
            gbTopping.Name = "gbTopping";
            gbTopping.Size = new Size(296, 196);
            gbTopping.TabIndex = 6;
            gbTopping.TabStop = false;
            gbTopping.Text = "Topping";
            gbTopping.Enter += gbTopping_Enter;
            // 
            // cbOnion
            // 
            cbOnion.AutoSize = true;
            cbOnion.Location = new Point(161, 48);
            cbOnion.Name = "cbOnion";
            cbOnion.Size = new Size(79, 26);
            cbOnion.TabIndex = 11;
            cbOnion.Tag = "5";
            cbOnion.Text = "Onion";
            cbOnion.UseVisualStyleBackColor = true;
            cbOnion.CheckedChanged += cbOnion_CheckedChanged;
            // 
            // cbExtraChees
            // 
            cbExtraChees.AutoSize = true;
            cbExtraChees.Location = new Point(6, 48);
            cbExtraChees.Name = "cbExtraChees";
            cbExtraChees.Size = new Size(133, 26);
            cbExtraChees.TabIndex = 8;
            cbExtraChees.Tag = "5";
            cbExtraChees.Text = "Extra Chees";
            cbExtraChees.UseVisualStyleBackColor = true;
            cbExtraChees.CheckedChanged += cbExtraChees_CheckedChanged;
            // 
            // cbGreenPaper
            // 
            cbGreenPaper.AutoSize = true;
            cbGreenPaper.Location = new Point(161, 127);
            cbGreenPaper.Name = "cbGreenPaper";
            cbGreenPaper.Size = new Size(138, 26);
            cbGreenPaper.TabIndex = 10;
            cbGreenPaper.Tag = "5";
            cbGreenPaper.Text = "Green Paper";
            cbGreenPaper.UseVisualStyleBackColor = true;
            cbGreenPaper.CheckedChanged += cbGreenPaper_CheckedChanged;
            // 
            // cbOlives
            // 
            cbOlives.AutoSize = true;
            cbOlives.Location = new Point(161, 88);
            cbOlives.Name = "cbOlives";
            cbOlives.Size = new Size(82, 26);
            cbOlives.TabIndex = 9;
            cbOlives.Tag = "5";
            cbOlives.Text = "Olives";
            cbOlives.UseVisualStyleBackColor = true;
            cbOlives.CheckedChanged += cbOlives_CheckedChanged;
            // 
            // cbTomatom
            // 
            cbTomatom.AutoSize = true;
            cbTomatom.Location = new Point(6, 127);
            cbTomatom.Name = "cbTomatom";
            cbTomatom.Size = new Size(118, 26);
            cbTomatom.TabIndex = 7;
            cbTomatom.Tag = "5";
            cbTomatom.Text = "Tomatoms";
            cbTomatom.UseVisualStyleBackColor = true;
            cbTomatom.CheckedChanged += cbTomatom_CheckedChanged;
            // 
            // gbWhereToEat
            // 
            gbWhereToEat.Controls.Add(rbTakeOut);
            gbWhereToEat.Controls.Add(rbEatIn);
            gbWhereToEat.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbWhereToEat.Location = new Point(356, 402);
            gbWhereToEat.Name = "gbWhereToEat";
            gbWhereToEat.Size = new Size(220, 100);
            gbWhereToEat.TabIndex = 7;
            gbWhereToEat.TabStop = false;
            gbWhereToEat.Text = "Where To Eat";
            // 
            // rbTakeOut
            // 
            rbTakeOut.AutoSize = true;
            rbTakeOut.Location = new Point(116, 43);
            rbTakeOut.Name = "rbTakeOut";
            rbTakeOut.Size = new Size(103, 26);
            rbTakeOut.TabIndex = 9;
            rbTakeOut.Text = "Take Out";
            rbTakeOut.UseVisualStyleBackColor = true;
            rbTakeOut.CheckedChanged += rbTakeOut_CheckedChanged;
            // 
            // rbEatIn
            // 
            rbEatIn.AutoSize = true;
            rbEatIn.Checked = true;
            rbEatIn.Location = new Point(16, 43);
            rbEatIn.Name = "rbEatIn";
            rbEatIn.Size = new Size(77, 26);
            rbEatIn.TabIndex = 8;
            rbEatIn.TabStop = true;
            rbEatIn.Tag = "0";
            rbEatIn.Text = "Eat In";
            rbEatIn.UseVisualStyleBackColor = true;
            rbEatIn.CheckedChanged += rbEatIn_CheckedChanged;
            // 
            // btnOrderPizza
            // 
            btnOrderPizza.BackColor = Color.Black;
            btnOrderPizza.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnOrderPizza.FlatStyle = FlatStyle.Flat;
            btnOrderPizza.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrderPizza.ForeColor = Color.White;
            btnOrderPizza.Location = new Point(350, 509);
            btnOrderPizza.Name = "btnOrderPizza";
            btnOrderPizza.Size = new Size(135, 53);
            btnOrderPizza.TabIndex = 8;
            btnOrderPizza.Text = "Order Pizaa";
            btnOrderPizza.UseVisualStyleBackColor = false;
            btnOrderPizza.Click += btnOrderPizza_Click;
            // 
            // btnResetForm
            // 
            btnResetForm.BackColor = Color.Black;
            btnResetForm.FlatAppearance.MouseOverBackColor = Color.Red;
            btnResetForm.FlatStyle = FlatStyle.Flat;
            btnResetForm.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResetForm.ForeColor = Color.White;
            btnResetForm.Location = new Point(514, 509);
            btnResetForm.Name = "btnResetForm";
            btnResetForm.Size = new Size(135, 53);
            btnResetForm.TabIndex = 9;
            btnResetForm.Text = "Reset Form";
            btnResetForm.UseVisualStyleBackColor = false;
            btnResetForm.Click += btnResetForm_Click;
            // 
            // gbSummary
            // 
            gbSummary.Controls.Add(lblWhereToEat);
            gbSummary.Controls.Add(lblCrustType);
            gbSummary.Controls.Add(lblToppings);
            gbSummary.Controls.Add(lblSize);
            gbSummary.Controls.Add(label6);
            gbSummary.Controls.Add(label5);
            gbSummary.Controls.Add(label4);
            gbSummary.Controls.Add(label3);
            gbSummary.Controls.Add(label2);
            gbSummary.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbSummary.Location = new Point(740, 149);
            gbSummary.Name = "gbSummary";
            gbSummary.Size = new Size(255, 308);
            gbSummary.TabIndex = 10;
            gbSummary.TabStop = false;
            gbSummary.Text = "Summary";
            // 
            // lblWhereToEat
            // 
            lblWhereToEat.AutoSize = true;
            lblWhereToEat.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWhereToEat.Location = new Point(149, 215);
            lblWhereToEat.Name = "lblWhereToEat";
            lblWhereToEat.Size = new Size(47, 18);
            lblWhereToEat.TabIndex = 8;
            lblWhereToEat.Text = "Eat In";
            lblWhereToEat.Click += lblWhereToEat_Click;
            // 
            // lblCrustType
            // 
            lblCrustType.AutoSize = true;
            lblCrustType.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCrustType.Location = new Point(131, 178);
            lblCrustType.Name = "lblCrustType";
            lblCrustType.Size = new Size(37, 18);
            lblCrustType.TabIndex = 7;
            lblCrustType.Text = "Thin";
            // 
            // lblToppings
            // 
            lblToppings.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblToppings.Location = new Point(16, 111);
            lblToppings.Name = "lblToppings";
            lblToppings.Size = new Size(233, 63);
            lblToppings.TabIndex = 6;
            lblToppings.Text = "No Toppings";
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSize.Location = new Point(76, 52);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(47, 18);
            lblSize.TabIndex = 5;
            lblSize.Text = "Small";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 262);
            label6.Name = "label6";
            label6.Size = new Size(109, 22);
            label6.TabIndex = 4;
            label6.Text = "Total Price :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 213);
            label5.Name = "label5";
            label5.Size = new Size(136, 22);
            label5.TabIndex = 3;
            label5.Text = "Where To Eat :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 174);
            label4.Name = "label4";
            label4.Size = new Size(112, 22);
            label4.TabIndex = 2;
            label4.Text = "Crust Type :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 89);
            label3.Name = "label3";
            label3.Size = new Size(98, 22);
            label3.TabIndex = 1;
            label3.Text = "Toppings :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 49);
            label2.Name = "label2";
            label2.Size = new Size(57, 22);
            label2.TabIndex = 0;
            label2.Text = "Size :";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Protest Revolution", 65F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.ForeColor = Color.FromArgb(0, 192, 0);
            lblTotalPrice.Location = new Point(781, 445);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(159, 135);
            lblTotalPrice.TabIndex = 11;
            lblTotalPrice.Text = "$0";
            lblTotalPrice.Click += lblTotalPrice_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1007, 576);
            Controls.Add(lblTotalPrice);
            Controls.Add(gbSummary);
            Controls.Add(btnResetForm);
            Controls.Add(btnOrderPizza);
            Controls.Add(gbWhereToEat);
            Controls.Add(gbTopping);
            Controls.Add(gbCrustType);
            Controls.Add(gbSize);
            Controls.Add(label1);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Pizza Order";
            Load += Form1_Load;
            gbSize.ResumeLayout(false);
            gbSize.PerformLayout();
            gbCrustType.ResumeLayout(false);
            gbCrustType.PerformLayout();
            gbTopping.ResumeLayout(false);
            gbTopping.PerformLayout();
            gbWhereToEat.ResumeLayout(false);
            gbWhereToEat.PerformLayout();
            gbSummary.ResumeLayout(false);
            gbSummary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private GroupBox gbSize;
        private RadioButton rbMeduim;
        private RadioButton rbSmall;
        private RadioButton rbLarg;
        private GroupBox gbCrustType;
        private RadioButton rbThink;
        private RadioButton rbThin;
        private CheckBox cbMushroom;
        private GroupBox gbTopping;
        private CheckBox cbOnion;
        private CheckBox cbExtraChees;
        private CheckBox cbGreenPaper;
        private CheckBox cbOlives;
        private CheckBox cbTomatom;
        private GroupBox gbWhereToEat;
        private RadioButton rbTakeOut;
        private RadioButton rbEatIn;
        private Button btnOrderPizza;
        private Button btnResetForm;
        private GroupBox gbSummary;
        private Label label3;
        private Label label2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label lblSize;
        private Label lblWhereToEat;
        private Label lblCrustType;
        private Label lblToppings;
        private Label lblTotalPrice;
    }
}
