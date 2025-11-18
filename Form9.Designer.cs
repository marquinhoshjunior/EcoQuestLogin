namespace EcoQuestLogin
{
    partial class Form9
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            button2 = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            button5 = new System.Windows.Forms.Button();
            button6 = new System.Windows.Forms.Button();
            button7 = new System.Windows.Forms.Button();
            lblSaldo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(983, 374);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(320, 141);
            button2.TabIndex = 1;
            button2.Text = "Jogar o lixo em qualquer lugar para ele desaparecer sozinho.";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(983, 551);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(320, 144);
            button3.TabIndex = 2;
            button3.Text = "Enterrar resíduos para que eles sumam rapidamente.";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(527, 551);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(320, 144);
            button4.TabIndex = 3;
            button4.Text = "Queimar todo o lixo para produzir energia.";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._7;
            pictureBox1.Location = new System.Drawing.Point(-9, -39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(1955, 1082);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // button5
            // 
            button5.BackgroundImage = Properties.Resources.signout_106525;
            button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            button5.Location = new System.Drawing.Point(44, 947);
            button5.Name = "button5";
            button5.Size = new System.Drawing.Size(60, 57);
            button5.TabIndex = 6;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new System.Drawing.Point(527, 374);
            button6.Name = "button6";
            button6.Size = new System.Drawing.Size(320, 141);
            button6.TabIndex = 12;
            button6.Text = "Transformar materiais usados em novos produtos";
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            button7.BackgroundImage = (System.Drawing.Image)resources.GetObject("button7.BackgroundImage");
            button7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            button7.Location = new System.Drawing.Point(1630, 834);
            button7.Name = "button7";
            button7.Size = new System.Drawing.Size(60, 57);
            button7.TabIndex = 13;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new System.Drawing.Point(467, 9);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new System.Drawing.Size(50, 20);
            lblSaldo.TabIndex = 14;
            lblSaldo.Text = "label1";
            // 
            // Form9
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1902, 1033);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(pictureBox1);
            Controls.Add(lblSaldo);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "Form9";
            Text = "Quiz Fácil: 1/10";
            Load += Form9_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Label lblSaldo;
    }
}