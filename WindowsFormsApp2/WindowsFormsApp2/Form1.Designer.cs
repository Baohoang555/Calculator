namespace WindowsFormsApp2
{
    partial class Form1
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btC = new System.Windows.Forms.Button();
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.btDivide = new System.Windows.Forms.Button();
            this.btBy = new System.Windows.Forms.Button();
            this.btDot = new System.Windows.Forms.Button();
            this.nb0 = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.btMutiple = new System.Windows.Forms.Button();
            this.nb3 = new System.Windows.Forms.Button();
            this.nb2 = new System.Windows.Forms.Button();
            this.nb1 = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.nb5 = new System.Windows.Forms.Button();
            this.btMinus = new System.Windows.Forms.Button();
            this.nb6 = new System.Windows.Forms.Button();
            this.nb4 = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btPlus = new System.Windows.Forms.Button();
            this.nb9 = new System.Windows.Forms.Button();
            this.nb8 = new System.Windows.Forms.Button();
            this.nb7 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(604, 720);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btC);
            this.panel4.Controls.Add(this.txtDisplay);
            this.panel4.Location = new System.Drawing.Point(6, 12);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(594, 143);
            this.panel4.TabIndex = 0;
            // 
            // btC
            // 
            this.btC.Location = new System.Drawing.Point(447, 3);
            this.btC.Name = "btC";
            this.btC.Size = new System.Drawing.Size(144, 137);
            this.btC.TabIndex = 6;
            this.btC.Text = "C";
            this.btC.UseVisualStyleBackColor = true;
            this.btC.Click += new System.EventHandler(this.btC_Click);
            // 
            // txtDisplay
            // 
            this.txtDisplay.Location = new System.Drawing.Point(2, 3);
            this.txtDisplay.Multiline = true;
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.Size = new System.Drawing.Size(442, 137);
            this.txtDisplay.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel8);
            this.panel3.Controls.Add(this.panel6);
            this.panel3.Controls.Add(this.panel7);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Location = new System.Drawing.Point(6, 161);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(650, 562);
            this.panel3.TabIndex = 1;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.btDivide);
            this.panel8.Controls.Add(this.btBy);
            this.panel8.Controls.Add(this.btDot);
            this.panel8.Controls.Add(this.nb0);
            this.panel8.Location = new System.Drawing.Point(3, 426);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(591, 136);
            this.panel8.TabIndex = 3;
            // 
            // btDivide
            // 
            this.btDivide.Location = new System.Drawing.Point(447, 3);
            this.btDivide.Name = "btDivide";
            this.btDivide.Size = new System.Drawing.Size(144, 130);
            this.btDivide.TabIndex = 5;
            this.btDivide.Text = "/";
            this.btDivide.UseVisualStyleBackColor = true;
            this.btDivide.Click += new System.EventHandler(this.operator_Click);
            // 
            // btBy
            // 
            this.btBy.Location = new System.Drawing.Point(297, 0);
            this.btBy.Name = "btBy";
            this.btBy.Size = new System.Drawing.Size(144, 130);
            this.btBy.TabIndex = 4;
            this.btBy.Text = "=";
            this.btBy.UseVisualStyleBackColor = true;
            this.btBy.Click += new System.EventHandler(this.btBy_Click);
            // 
            // btDot
            // 
            this.btDot.Location = new System.Drawing.Point(147, 3);
            this.btDot.Name = "btDot";
            this.btDot.Size = new System.Drawing.Size(144, 130);
            this.btDot.TabIndex = 3;
            this.btDot.Text = ".";
            this.btDot.UseVisualStyleBackColor = true;
            this.btDot.Click += new System.EventHandler(this.btDot_Click);
            // 
            // nb0
            // 
            this.nb0.Location = new System.Drawing.Point(-3, 3);
            this.nb0.Name = "nb0";
            this.nb0.Size = new System.Drawing.Size(144, 130);
            this.nb0.TabIndex = 2;
            this.nb0.Text = "0";
            this.nb0.UseVisualStyleBackColor = true;
            this.nb0.Click += new System.EventHandler(this.button_Click);
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.btMutiple);
            this.panel6.Controls.Add(this.nb3);
            this.panel6.Controls.Add(this.nb2);
            this.panel6.Controls.Add(this.nb1);
            this.panel6.Location = new System.Drawing.Point(3, 287);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(591, 136);
            this.panel6.TabIndex = 3;
            // 
            // btMutiple
            // 
            this.btMutiple.Location = new System.Drawing.Point(447, 6);
            this.btMutiple.Name = "btMutiple";
            this.btMutiple.Size = new System.Drawing.Size(144, 130);
            this.btMutiple.TabIndex = 5;
            this.btMutiple.Text = "*";
            this.btMutiple.UseVisualStyleBackColor = true;
            this.btMutiple.Click += new System.EventHandler(this.operator_Click);
            // 
            // nb3
            // 
            this.nb3.Location = new System.Drawing.Point(297, 6);
            this.nb3.Name = "nb3";
            this.nb3.Size = new System.Drawing.Size(144, 130);
            this.nb3.TabIndex = 4;
            this.nb3.Text = "3";
            this.nb3.UseVisualStyleBackColor = true;
            this.nb3.Click += new System.EventHandler(this.button_Click);
            // 
            // nb2
            // 
            this.nb2.Location = new System.Drawing.Point(147, 6);
            this.nb2.Name = "nb2";
            this.nb2.Size = new System.Drawing.Size(144, 130);
            this.nb2.TabIndex = 3;
            this.nb2.Text = "2";
            this.nb2.UseVisualStyleBackColor = true;
            this.nb2.Click += new System.EventHandler(this.button_Click);
            // 
            // nb1
            // 
            this.nb1.Location = new System.Drawing.Point(-3, 3);
            this.nb1.Name = "nb1";
            this.nb1.Size = new System.Drawing.Size(144, 130);
            this.nb1.TabIndex = 2;
            this.nb1.Text = "1";
            this.nb1.UseVisualStyleBackColor = true;
            this.nb1.Click += new System.EventHandler(this.button_Click);
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.nb5);
            this.panel7.Controls.Add(this.btMinus);
            this.panel7.Controls.Add(this.nb6);
            this.panel7.Controls.Add(this.nb4);
            this.panel7.Location = new System.Drawing.Point(0, 145);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(594, 136);
            this.panel7.TabIndex = 2;
            // 
            // nb5
            // 
            this.nb5.Location = new System.Drawing.Point(150, 3);
            this.nb5.Name = "nb5";
            this.nb5.Size = new System.Drawing.Size(144, 130);
            this.nb5.TabIndex = 5;
            this.nb5.Text = "5";
            this.nb5.UseVisualStyleBackColor = true;
            this.nb5.Click += new System.EventHandler(this.button_Click);
            // 
            // btMinus
            // 
            this.btMinus.Location = new System.Drawing.Point(450, 6);
            this.btMinus.Name = "btMinus";
            this.btMinus.Size = new System.Drawing.Size(144, 130);
            this.btMinus.TabIndex = 4;
            this.btMinus.Text = "-";
            this.btMinus.UseVisualStyleBackColor = true;
            this.btMinus.Click += new System.EventHandler(this.operator_Click);
            // 
            // nb6
            // 
            this.nb6.Location = new System.Drawing.Point(300, 6);
            this.nb6.Name = "nb6";
            this.nb6.Size = new System.Drawing.Size(144, 130);
            this.nb6.TabIndex = 3;
            this.nb6.Text = "6";
            this.nb6.UseVisualStyleBackColor = true;
            this.nb6.Click += new System.EventHandler(this.button_Click);
            // 
            // nb4
            // 
            this.nb4.Location = new System.Drawing.Point(-3, 3);
            this.nb4.Name = "nb4";
            this.nb4.Size = new System.Drawing.Size(144, 130);
            this.nb4.TabIndex = 2;
            this.nb4.Text = "4";
            this.nb4.UseVisualStyleBackColor = true;
            this.nb4.Click += new System.EventHandler(this.button_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btPlus);
            this.panel5.Controls.Add(this.nb9);
            this.panel5.Controls.Add(this.nb8);
            this.panel5.Controls.Add(this.nb7);
            this.panel5.Location = new System.Drawing.Point(3, 3);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(591, 136);
            this.panel5.TabIndex = 1;
            // 
            // btPlus
            // 
            this.btPlus.Location = new System.Drawing.Point(447, 6);
            this.btPlus.Name = "btPlus";
            this.btPlus.Size = new System.Drawing.Size(144, 130);
            this.btPlus.TabIndex = 5;
            this.btPlus.Text = "+";
            this.btPlus.UseVisualStyleBackColor = true;
            this.btPlus.Click += new System.EventHandler(this.operator_Click);
            // 
            // nb9
            // 
            this.nb9.Location = new System.Drawing.Point(297, 3);
            this.nb9.Name = "nb9";
            this.nb9.Size = new System.Drawing.Size(144, 130);
            this.nb9.TabIndex = 4;
            this.nb9.Text = "9";
            this.nb9.UseVisualStyleBackColor = true;
            this.nb9.Click += new System.EventHandler(this.button_Click);
            // 
            // nb8
            // 
            this.nb8.Location = new System.Drawing.Point(147, 3);
            this.nb8.Name = "nb8";
            this.nb8.Size = new System.Drawing.Size(144, 130);
            this.nb8.TabIndex = 3;
            this.nb8.Text = "8";
            this.nb8.UseVisualStyleBackColor = true;
            this.nb8.Click += new System.EventHandler(this.button_Click);
            // 
            // nb7
            // 
            this.nb7.Location = new System.Drawing.Point(-3, 3);
            this.nb7.Name = "nb7";
            this.nb7.Size = new System.Drawing.Size(144, 130);
            this.nb7.TabIndex = 2;
            this.nb7.Text = "7";
            this.nb7.UseVisualStyleBackColor = true;
            this.nb7.Click += new System.EventHandler(this.button_Click);
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(3, 9);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(597, 146);
            this.panel2.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 725);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button nb7;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button btDivide;
        private System.Windows.Forms.Button btBy;
        private System.Windows.Forms.Button btDot;
        private System.Windows.Forms.Button nb0;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btMutiple;
        private System.Windows.Forms.Button nb3;
        private System.Windows.Forms.Button nb2;
        private System.Windows.Forms.Button nb1;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button nb5;
        private System.Windows.Forms.Button btMinus;
        private System.Windows.Forms.Button nb6;
        private System.Windows.Forms.Button nb4;
        private System.Windows.Forms.Button btPlus;
        private System.Windows.Forms.Button nb9;
        private System.Windows.Forms.Button nb8;
        private System.Windows.Forms.Button btC;
    }
}

